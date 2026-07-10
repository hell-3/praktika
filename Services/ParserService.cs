using Microsoft.Extensions.Logging;
using OddsParser.Models.DTOs;
using OddsParser.Models.Entities;
using OddsParser.Repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace OddsParser.Services
{
    public class ParserService : IParserService
    {
        private readonly IEventRepository _repository;
        private readonly ILogger<ParserService> _logger;

        private const int MaxParallelThreads = 4;
        private readonly SemaphoreSlim _semaphore = new(MaxParallelThreads);

        public ParserService(IEventRepository repository, ILogger<ParserService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task ParseJsonAsync(string jsonContent, CancellationToken cancellationToken)
        {
            RootObject root;
            try
            {
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                    DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
                };
                root = JsonSerializer.Deserialize<RootObject>(jsonContent, options);
            }
            catch (Exception ex)
            {
                await _repository.AddErrorAsync(new ErrorEntity
                {
                    ErrorMessage = $"JSON deserialization failed: {ex.Message}",
                    StackTrace = ex.StackTrace,
                    Timestamp = DateTime.UtcNow
                }, cancellationToken);

                _logger.LogError(ex, "Failed to deserialize JSON");
                return;
            }

            if (root?.Result?.Events == null || !root.Result.Events.Any())
            {
                await _repository.AddErrorAsync(new ErrorEntity
                {
                    ErrorMessage = "JSON does not contain a valid Events array or it's empty.",
                    Timestamp = DateTime.UtcNow
                }, cancellationToken);

                _logger.LogWarning("JSON does not contain valid Events array");
                return;
            }

            var cultureGroups = GroupEventsByCulture(root.Result.Events);

            _logger.LogInformation(
                $"Total events: {root.Result.Events.Count}, " +
                $"Groups: {cultureGroups.Count}, " +
                $"Max threads: {MaxParallelThreads}"
            );

            var tasks = cultureGroups.Select(group =>
                ProcessCultureGroupAsync(group, cancellationToken)
            );

            await Task.WhenAll(tasks);

            _logger.LogInformation("All groups processed successfully");
        }

        private List<CultureGroup> GroupEventsByCulture(List<EventDto> events)
        {
            var groups = new Dictionary<string, List<EventDto>>();

            foreach (var eventDto in events)
            {
                var cultureName = GetCultureFromEvent(eventDto);

                if (!groups.ContainsKey(cultureName))
                    groups[cultureName] = new List<EventDto>();

                groups[cultureName].Add(eventDto);
            }

            return BalanceGroups(groups);
        }

        private string GetCultureFromEvent(EventDto eventDto)
        {
            if (!string.IsNullOrWhiteSpace(eventDto.ISO))
            {
                return ConvertIsoToCulture(eventDto.ISO);
            }

            if (!string.IsNullOrWhiteSpace(eventDto.CategoryName))
            {
                if (eventDto.CategoryName.Contains("Iceland", StringComparison.OrdinalIgnoreCase))
                    return "is-IS";
                if (eventDto.CategoryName.Contains("Finland", StringComparison.OrdinalIgnoreCase))
                    return "fi-FI";
                if (eventDto.CategoryName.Contains("Spain", StringComparison.OrdinalIgnoreCase))
                    return "es-ES";
                if (eventDto.CategoryName.Contains("Uruguay", StringComparison.OrdinalIgnoreCase))
                    return "es-UY";
                if (eventDto.CategoryName.Contains("Europe", StringComparison.OrdinalIgnoreCase))
                    return "en-GB";
                if (eventDto.CategoryName.Contains("World", StringComparison.OrdinalIgnoreCase))
                    return "en-US";
            }

            if (!string.IsNullOrWhiteSpace(eventDto.ChampName))
            {
                if (eventDto.ChampName.Contains("Urvalsdeild", StringComparison.OrdinalIgnoreCase))
                    return "is-IS";
                if (eventDto.ChampName.Contains("Veikkausliiga", StringComparison.OrdinalIgnoreCase))
                    return "fi-FI";
                if (eventDto.ChampName.Contains("LaLiga", StringComparison.OrdinalIgnoreCase))
                    return "es-ES";
                if (eventDto.ChampName.Contains("Primera Division", StringComparison.OrdinalIgnoreCase))
                    return "es-UY";
            }

            return "en-US";
        }

        private string ConvertIsoToCulture(string iso)
        {
            return iso.ToLowerInvariant() switch
            {
                "isl" => "is-IS",
                "fin" => "fi-FI",
                "esp" => "es-ES",
                "eur" => "en-GB",
                "ury" => "es-UY",
                "usa" => "en-US",
                "gbr" => "en-GB",
                _ => $"{iso.ToLowerInvariant()}-{iso.ToUpperInvariant()}"
            };
        }

        private List<CultureGroup> BalanceGroups(Dictionary<string, List<EventDto>> groups)
        {
            var result = new List<CultureGroup>();

            if (groups.Count <= MaxParallelThreads)
            {
                foreach (var kvp in groups)
                {
                    result.Add(new CultureGroup
                    {
                        CultureName = kvp.Key,
                        Events = kvp.Value
                    });
                }
                return result;
            }

            var sortedGroups = groups.OrderBy(g => g.Value.Count).ToList();
            var balancedGroups = new List<List<EventDto>>();

            for (int i = 0; i < MaxParallelThreads; i++)
            {
                balancedGroups.Add(new List<EventDto>());
            }

            int groupIndex = 0;
            foreach (var group in sortedGroups)
            {
                balancedGroups[groupIndex % MaxParallelThreads].AddRange(group.Value);
                groupIndex++;
            }

            for (int i = 0; i < balancedGroups.Count; i++)
            {
                if (balancedGroups[i].Any())
                {
                    var cultureNames = string.Join(",",
                        sortedGroups.Where((g, idx) => idx % MaxParallelThreads == i)
                                    .Select(g => g.Key)
                    );

                    result.Add(new CultureGroup
                    {
                        CultureName = cultureNames,
                        Events = balancedGroups[i]
                    });
                }
            }

            return result;
        }


        private async Task ProcessCultureGroupAsync(CultureGroup group, CancellationToken cancellationToken)
        {
            try
            {
                var culture = new CultureInfo(group.CultureName.Split(',')[0].Trim());
                Thread.CurrentThread.CurrentCulture = culture;
                Thread.CurrentThread.CurrentUICulture = culture;

                _logger.LogInformation(
                    $"THREAD {Thread.CurrentThread.ManagedThreadId} | " +
                    $"CULTURE: {culture.Name} | " +
                    $"EVENTS: {group.Events.Count} | " +
                    $"TIME: {DateTime.Now:HH:mm:ss.fff}"
                );

                var tasks = group.Events.Select(eventDto =>
                    ProcessEventAsync(eventDto, cancellationToken)
                );
                await Task.WhenAll(tasks);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error processing group {group.CultureName}");
            }
        }

        private async Task ProcessEventAsync(EventDto eventDto, CancellationToken cancellationToken)
        {
            try
            {
                if (eventDto.Id == 0)
                    throw new ValidationException($"Event has invalid Id (0)");

                if (string.IsNullOrWhiteSpace(eventDto.Name))
                    throw new ValidationException($"Event with Id {eventDto.Id} has empty Name");

                ValidateEvent(eventDto);

                var eventEntity = MapToEntity(eventDto);
                await _repository.SaveEventAsync(eventEntity, cancellationToken);

                _logger.LogInformation(
                    $"Event {eventDto.Id} | " +
                    $"Thread: {Thread.CurrentThread.ManagedThreadId} | " +
                    $"Culture: {Thread.CurrentThread.CurrentCulture.Name}"
                );
            }
            catch (ValidationException ex)
            {
                await _repository.AddErrorAsync(new ErrorEntity
                {
                    EventId = null,
                    ErrorMessage = $"Validation failed for event {eventDto.Id}: {ex.Message}",
                    StackTrace = ex.StackTrace,
                    Timestamp = DateTime.UtcNow
                }, cancellationToken);

                _logger.LogWarning(ex, $"Validation error for event {eventDto.Id}: {ex.Message}");
            }
            catch (Exception ex)
            {
                await _repository.AddErrorAsync(new ErrorEntity
                {
                    EventId = null,
                    ErrorMessage = $"Error processing event {eventDto.Id}: {ex.Message}",
                    StackTrace = ex.StackTrace,
                    Timestamp = DateTime.UtcNow
                }, cancellationToken);

                _logger.LogError(ex, $"Failed to process event {eventDto.Id}");
            }
        }

        private void ValidateEvent(EventDto dto)
        {
            var errors = new List<string>();

            if (dto.Id == 0)
                errors.Add("Id is empty or zero");

            if (string.IsNullOrWhiteSpace(dto.Name))
                errors.Add("Name is empty");

            if (dto.EventDate == default || dto.EventDate == DateTime.MinValue)
                errors.Add("EventDate is invalid");

            if (dto.SportId == 0)
                errors.Add("SportId is empty");

            if (dto.CategoryId == 0)
                errors.Add("CategoryId is empty");

            if (dto.ChampId == 0)
                errors.Add("ChampId is empty");

            if (string.IsNullOrWhiteSpace(dto.ISO))
                errors.Add("ISO is empty (required field)");

            if (dto.Items == null || !dto.Items.Any())
                errors.Add("No markets found");

            if (dto.Competitors == null || dto.Competitors.Count < 2)
                errors.Add("Less than 2 competitors");

            if (errors.Any())
                throw new ValidationException(string.Join("; ", errors));
        }

        private EventEntity MapToEntity(EventDto dto)
        {
            ValidateEvent(dto);

            var eventEntity = new EventEntity
            {
                ExternalId = dto.Id,
                SportId = dto.SportId,
                SportTypeId = dto.SportTypeId,
                SportName = dto.SportName ?? string.Empty,
                SportIcon = dto.SportIcon ?? string.Empty,
                CategoryId = dto.CategoryId,
                CategoryName = dto.CategoryName ?? string.Empty,
                ChampId = dto.ChampId,
                ChampName = dto.ChampName ?? string.Empty,
                Name = dto.Name,
                EventDate = dto.EventDate,
                EventCode = dto.EventCode,
                Status = dto.Status,
                ExtId = dto.ExtId ?? string.Empty,
                IsPromo = dto.IsPromo,
                IsLiveStream = dto.IsLiveStream,
                EventType = dto.EventType,
                Node = dto.Node ?? string.Empty,
                IsLiveEvent = dto.IsLiveEvent,
                ISO = dto.ISO,
                CompetitorsCount = dto.CompetitorsCount,
                CategoryOrder = dto.CategoryOrder,
                IsParlay = dto.IsParlay,
                BD = dto.BD,
                IsVirtual = dto.IsVirtual,
                IsLiveBooked = dto.IsLiveBooked,
                IsSafe = dto.IsSafe,
                DbId = dto.DbId,
                SelectionsCount = dto.SelectionsCount,
                MarketsCount = dto.MarketsCount,
            };

            if (dto.Items != null)
            {
                eventEntity.Markets = dto.Items.Select(mDto => new MarketEntity
                {
                    ExternalId = mDto.Id,
                    Name = mDto.Name ?? string.Empty,
                    MarketTypeId = mDto.MarketTypeId ?? string.Empty,
                    OrgMarketTypeId = mDto.OrgMarketTypeId,
                    ColumnCount = mDto.ColumnCount,
                    Status = mDto.Status,
                    SportMarketId = mDto.SportMarketId,
                    MColumnCount = mDto.MColumnCount,
                    Template = mDto.Template,
                    ShortName = mDto.ShortName ?? string.Empty,
                    BD = mDto.BD,
                    Selections = mDto.Items?.Select(sDto => new SelectionEntity
                    {
                        ExternalId = sDto.Id,
                        MobileColumnNum = sDto.MobileColumnNum,
                        ColumnNum = sDto.ColumnNum,
                        MB = sDto.MB,
                        Name = sDto.Name ?? string.Empty,
                        Result = sDto.Result,
                        Price = (decimal)sDto.Price,
                        SelectionTypeId = sDto.SelectionTypeId,
                        IsActive = sDto.IsActive,
                        IntSelectionId = sDto.IntSelectionId,
                        BD = sDto.BD
                    }).ToList() ?? new List<SelectionEntity>()
                }).ToList();
            }
            else
            {
                eventEntity.Markets = new List<MarketEntity>();
            }

            if (dto.Competitors != null)
            {
                eventEntity.Competitors = dto.Competitors.Select(cDto => new CompetitorEntity
                {
                    ExternalId = cDto.Id,
                    Name = cDto.Name ?? string.Empty,
                    Order = cDto.Order
                }).ToList();
            }
            else
            {
                eventEntity.Competitors = new List<CompetitorEntity>();
            }

            return eventEntity;
        }
    }

    public class CultureGroup
    {
        public string CultureName { get; set; } = string.Empty;
        public List<EventDto> Events { get; set; } = new();
    }
}