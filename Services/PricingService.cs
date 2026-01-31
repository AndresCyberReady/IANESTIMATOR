using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using IANESTIMATOR.Models;

namespace IANESTIMATOR.Services
{
    public class PricingService
    {
        private PricingData? _pricingData;
        private readonly string _pricingFilePath;
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true,
            WriteIndented = true,
            Converters = { new JsonStringEnumConverter() }
        };

        public PricingService()
        {
            // Store pricing in user's app data folder
            var appDataPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "IANESTIMATOR");

            Directory.CreateDirectory(appDataPath);
            _pricingFilePath = Path.Combine(appDataPath, "pricing.json");
        }

        /// <summary>
        /// Load pricing data from file or embedded resource
        /// </summary>
        public PricingData LoadPricing()
        {
            if (_pricingData != null)
                return _pricingData;

            // Try to load from user's file first
            if (File.Exists(_pricingFilePath))
            {
                try
                {
                    string json = File.ReadAllText(_pricingFilePath);
                    _pricingData = DeserializePricingData(json);
                    if (_pricingData != null)
                        return _pricingData;
                }
                catch
                {
                    // Fall through to load defaults
                }
            }

            // Load from embedded resource
            _pricingData = LoadDefaultPricing();
            return _pricingData;
        }

        /// <summary>
        /// Load default pricing from embedded resource
        /// </summary>
        private PricingData LoadDefaultPricing()
        {
            var assembly = Assembly.GetExecutingAssembly();
            var resourceName = "IANESTIMATOR.Resources.DefaultPricing.json";

            using var stream = assembly.GetManifestResourceStream(resourceName);
            if (stream == null)
            {
                // Return hardcoded defaults if resource not found
                return CreateHardcodedDefaults();
            }

            using var reader = new StreamReader(stream);
            string json = reader.ReadToEnd();

            return DeserializePricingData(json) ?? CreateHardcodedDefaults();
        }

        /// <summary>
        /// Deserialize pricing data from JSON
        /// </summary>
        private PricingData? DeserializePricingData(string json)
        {
            try
            {
                var jsonDoc = JsonDocument.Parse(json);
                var root = jsonDoc.RootElement;

                var pricing = new PricingData
                {
                    DefaultLaborRatePerHour = root.GetProperty("defaultLaborRatePerHour").GetDecimal(),
                    DefaultWasteFactorPercent = root.GetProperty("defaultWasteFactorPercent").GetDecimal(),
                    DefaultTaxRate = root.GetProperty("defaultTaxRate").GetDecimal()
                };

                // Parse materials
                foreach (var mat in root.GetProperty("materials").EnumerateArray())
                {
                    if (Enum.TryParse<MaterialType>(mat.GetProperty("type").GetString(), out var type))
                    {
                        pricing.Materials.Add(new Material
                        {
                            Type = type,
                            DisplayName = mat.GetProperty("displayName").GetString() ?? "",
                            Category = mat.GetProperty("category").GetString() ?? "",
                            PricePerUnit = mat.GetProperty("pricePerUnit").GetDecimal(),
                            Unit = mat.GetProperty("unit").GetString() ?? "",
                            SheetWidth = mat.GetProperty("sheetWidth").GetDecimal(),
                            SheetHeight = mat.GetProperty("sheetHeight").GetDecimal(),
                            Thickness = mat.GetProperty("thickness").GetDecimal()
                        });
                    }
                }

                // Parse hardware
                foreach (var hw in root.GetProperty("hardwareItems").EnumerateArray())
                {
                    if (Enum.TryParse<HardwareType>(hw.GetProperty("type").GetString(), out var type))
                    {
                        pricing.HardwareItems.Add(new Hardware
                        {
                            Type = type,
                            DisplayName = hw.GetProperty("displayName").GetString() ?? "",
                            Category = hw.GetProperty("category").GetString() ?? "",
                            PricePerUnit = hw.GetProperty("pricePerUnit").GetDecimal(),
                            Unit = hw.GetProperty("unit").GetString() ?? "",
                            QuantityPerDoor = hw.GetProperty("quantityPerDoor").GetInt32(),
                            QuantityPerDrawer = hw.GetProperty("quantityPerDrawer").GetInt32()
                        });
                    }
                }

                // Parse finish prices
                foreach (var prop in root.GetProperty("finishPricesPerSquareFoot").EnumerateObject())
                {
                    if (Enum.TryParse<FinishOption>(prop.Name, out var finish))
                    {
                        pricing.FinishPricesPerSquareFoot[finish] = prop.Value.GetDecimal();
                    }
                }

                // Parse door style multipliers
                foreach (var prop in root.GetProperty("doorStyleMultipliers").EnumerateObject())
                {
                    if (Enum.TryParse<DoorStyle>(prop.Name, out var style))
                    {
                        pricing.DoorStyleMultipliers[style] = prop.Value.GetDecimal();
                    }
                }

                if (root.TryGetProperty("lastUpdated", out var lastUpdated))
                {
                    if (DateTime.TryParse(lastUpdated.GetString(), out var date))
                    {
                        pricing.LastUpdated = date;
                    }
                }

                return pricing;
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Create hardcoded default pricing as fallback
        /// </summary>
        private PricingData CreateHardcodedDefaults()
        {
            var pricing = new PricingData
            {
                DefaultLaborRatePerHour = 65.00m,
                DefaultWasteFactorPercent = 12.0m,
                DefaultTaxRate = 0.0825m
            };

            // Add default materials
            pricing.Materials.AddRange(new[]
            {
                new Material { Type = MaterialType.Plywood_Maple, DisplayName = "Maple Plywood 3/4\"", Category = "Sheet Goods", PricePerUnit = 72.00m, Unit = "4x8 sheet", SheetWidth = 48, SheetHeight = 96, Thickness = 0.75m },
                new Material { Type = MaterialType.Plywood_Birch, DisplayName = "Birch Plywood 3/4\"", Category = "Sheet Goods", PricePerUnit = 55.00m, Unit = "4x8 sheet", SheetWidth = 48, SheetHeight = 96, Thickness = 0.75m },
                new Material { Type = MaterialType.MDF_Standard, DisplayName = "MDF 3/4\"", Category = "Sheet Goods", PricePerUnit = 42.00m, Unit = "4x8 sheet", SheetWidth = 48, SheetHeight = 96, Thickness = 0.75m },
                new Material { Type = MaterialType.Hardwood_Maple, DisplayName = "Solid Maple", Category = "Hardwood", PricePerUnit = 8.50m, Unit = "board foot", Thickness = 0.75m }
            });

            // Add default hardware
            pricing.HardwareItems.AddRange(new[]
            {
                new Hardware { Type = HardwareType.Hinge_Concealed_SoftClose, DisplayName = "Blum Soft-Close Hinge", Category = "Hinges", PricePerUnit = 8.50m, Unit = "each", QuantityPerDoor = 2 },
                new Hardware { Type = HardwareType.DrawerSlide_SoftClose_FullExtension, DisplayName = "Soft-Close Full Extension Slides", Category = "Drawer Slides", PricePerUnit = 32.00m, Unit = "pair", QuantityPerDrawer = 1 },
                new Hardware { Type = HardwareType.Pull_Bar_128mm, DisplayName = "Bar Pull 128mm", Category = "Pulls", PricePerUnit = 5.25m, Unit = "each", QuantityPerDoor = 1, QuantityPerDrawer = 1 }
            });

            // Add finish prices
            pricing.FinishPricesPerSquareFoot[FinishOption.Unfinished] = 0m;
            pricing.FinishPricesPerSquareFoot[FinishOption.Paint_Standard] = 3.50m;
            pricing.FinishPricesPerSquareFoot[FinishOption.Paint_Premium] = 5.50m;
            pricing.FinishPricesPerSquareFoot[FinishOption.Stain_Standard] = 4.00m;
            pricing.FinishPricesPerSquareFoot[FinishOption.Lacquer_Clear] = 5.00m;

            // Add door style multipliers
            pricing.DoorStyleMultipliers[DoorStyle.FlatPanel] = 1.0m;
            pricing.DoorStyleMultipliers[DoorStyle.Shaker] = 1.15m;
            pricing.DoorStyleMultipliers[DoorStyle.RaisedPanel] = 1.30m;
            pricing.DoorStyleMultipliers[DoorStyle.Glass] = 1.50m;

            return pricing;
        }

        /// <summary>
        /// Save pricing data to file
        /// </summary>
        public void SavePricing(PricingData pricing)
        {
            pricing.LastUpdated = DateTime.Now;
            _pricingData = pricing;

            var json = SerializePricingData(pricing);
            File.WriteAllText(_pricingFilePath, json);
        }

        /// <summary>
        /// Serialize pricing data to JSON
        /// </summary>
        private string SerializePricingData(PricingData pricing)
        {
            var obj = new
            {
                lastUpdated = pricing.LastUpdated.ToString("yyyy-MM-dd"),
                defaultLaborRatePerHour = pricing.DefaultLaborRatePerHour,
                defaultWasteFactorPercent = pricing.DefaultWasteFactorPercent,
                defaultTaxRate = pricing.DefaultTaxRate,
                materials = pricing.Materials.Select(m => new
                {
                    type = m.Type.ToString(),
                    displayName = m.DisplayName,
                    category = m.Category,
                    pricePerUnit = m.PricePerUnit,
                    unit = m.Unit,
                    sheetWidth = m.SheetWidth,
                    sheetHeight = m.SheetHeight,
                    thickness = m.Thickness
                }),
                hardwareItems = pricing.HardwareItems.Select(h => new
                {
                    type = h.Type.ToString(),
                    displayName = h.DisplayName,
                    category = h.Category,
                    pricePerUnit = h.PricePerUnit,
                    unit = h.Unit,
                    quantityPerDoor = h.QuantityPerDoor,
                    quantityPerDrawer = h.QuantityPerDrawer
                }),
                finishPricesPerSquareFoot = pricing.FinishPricesPerSquareFoot.ToDictionary(
                    kv => kv.Key.ToString(),
                    kv => kv.Value),
                doorStyleMultipliers = pricing.DoorStyleMultipliers.ToDictionary(
                    kv => kv.Key.ToString(),
                    kv => kv.Value)
            };

            return JsonSerializer.Serialize(obj, JsonOptions);
        }

        /// <summary>
        /// Reset pricing to defaults
        /// </summary>
        public PricingData ResetToDefaults()
        {
            if (File.Exists(_pricingFilePath))
            {
                File.Delete(_pricingFilePath);
            }

            _pricingData = null;
            return LoadPricing();
        }

        /// <summary>
        /// Get material price for a specific type
        /// </summary>
        public decimal GetMaterialPrice(MaterialType type)
        {
            var pricing = LoadPricing();
            return pricing.GetMaterial(type)?.PricePerUnit ?? 0m;
        }

        /// <summary>
        /// Get hardware price for a specific type
        /// </summary>
        public decimal GetHardwarePrice(HardwareType type)
        {
            var pricing = LoadPricing();
            return pricing.GetHardware(type)?.PricePerUnit ?? 0m;
        }

        /// <summary>
        /// Get finish price per square foot
        /// </summary>
        public decimal GetFinishPricePerSqFt(FinishOption finish)
        {
            var pricing = LoadPricing();
            return pricing.GetFinishPrice(finish);
        }
    }
}
