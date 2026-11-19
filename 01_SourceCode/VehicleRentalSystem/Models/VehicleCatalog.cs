using System;
using System.Collections.Generic;
using System.Linq;

namespace VehicleRentalSystem.Models
{
    /// <summary>
    /// Türkiye ve dünya genelindeki (Avrupa, Amerika, Asya, İngiltere, İtalya) 55 resmi araç markasını,
    /// 450+ gerçek araç modelini ve müşteri isim/soyisim doğrulama sözlüğünü barındıran katalog sınıfı.
    /// </summary>
    public static class VehicleCatalog
    {
        private static readonly Dictionary<string, string[]> _brandModels = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
        {
            { "Alfa Romeo", new[] { "Giulia", "Stelvio", "Tonale", "Giulietta", "MiTo" } },
            { "Aston Martin", new[] { "DB11", "DB12", "DBX", "Vantage", "DBS" } },
            { "Audi", new[] { "A1", "A3", "A4", "A5", "A6", "A7", "A8", "Q2", "Q3", "Q5", "Q7", "Q8", "e-tron GT", "RS6" } },
            { "Bentley", new[] { "Continental GT", "Flying Spur", "Bentayga" } },
            { "BMW", new[] { "118i", "218i Gran Coupe", "320i", "330i", "420i", "520i", "530i", "740d", "X1", "X2", "X3", "X5", "X6", "X7", "i4", "iX", "iX3", "M3", "M5" } },
            { "Bugatti", new[] { "Chiron", "Veyron", "Mistral" } },
            { "BYD", new[] { "Atto 3", "Seal", "Seal U", "Han", "Tang", "Dolphin" } },
            { "Cadillac", new[] { "Escalade", "CT4", "CT5", "XT4", "XT5", "XT6", "Lyriq" } },
            { "Chery", new[] { "Omoda 5", "Tiggo 7 Pro", "Tiggo 8 Pro", "Arrizo 8" } },
            { "Chevrolet", new[] { "Camaro", "Corvette", "Cruze", "Aveo", "Captiva", "Trax", "Malibu", "Tahoe", "Suburban", "Silverado" } },
            { "Chrysler", new[] { "300C", "Pacifica", "Voyager" } },
            { "Citroen", new[] { "C3", "C3 Aircross", "C4", "C4 X", "C5 Aircross", "C-Elysee", "Berlingo", "Jumpy", "Jumper", "Ami" } },
            { "Cupra", new[] { "Formentor", "Leon", "Ateca", "Born", "Tavascan" } },
            { "Dacia", new[] { "Duster", "Sandero", "Sandero Stepway", "Jogger", "Spring", "Dokker", "Lodgy" } },
            { "Dodge", new[] { "Charger", "Challenger", "Durango", "Hornet", "RAM 1500", "RAM 2500" } },
            { "DS Automobiles", new[] { "DS 3", "DS 4", "DS 7", "DS 9" } },
            { "Ferrari", new[] { "Roma", "Portofino", "F8 Tributo", "296 GTB", "SF90 Stradale", "812 Superfast", "Purosangue" } },
            { "Fiat", new[] { "Egea Sedan", "Egea Cross", "Egea Hatchback", "500", "500e", "500X", "Panda", "Tipo", "Doblo", "Fiorino", "Ducato", "Scudo" } },
            { "Ford", new[] { "Fiesta", "Focus", "Mondeo", "Mustang", "Mustang Mach-E", "Puma", "Kuga", "Explorer", "Bronco", "Ranger", "F-150", "Tourneo Courier", "Transit Courier", "Transit Custom", "Transit" } },
            { "Genesis", new[] { "G70", "G80", "G90", "GV60", "GV70", "GV80" } },
            { "GMC", new[] { "Yukon", "Terrain", "Acadia", "Sierra 1500", "Hummer EV" } },
            { "Honda", new[] { "Civic", "City", "Jazz", "Accord", "HR-V", "CR-V", "ZR-V", "Type R" } },
            { "Hyundai", new[] { "i10", "i20", "i30", "Elantra", "Sonata", "Bayon", "Kona", "Tucson", "Santa Fe", "Ioniq 5", "Ioniq 6", "Staria", "H-100" } },
            { "Infiniti", new[] { "Q50", "Q60", "QX50", "QX55", "QX60", "QX80" } },
            { "Isuzu", new[] { "D-Max", "NPR", "NLR", "Turkuaz" } },
            { "Jaguar", new[] { "XE", "XF", "F-Type", "E-Pace", "F-Pace", "I-Pace" } },
            { "Jeep", new[] { "Avenger", "Renegade", "Compass", "Cherokee", "Grand Cherokee", "Wrangler", "Gladiator" } },
            { "Kia", new[] { "Picanto", "Rio", "Cerato", "Ceed", "XCeed", "Stonic", "Niro", "Sportage", "Sorento", "EV6", "EV9", "Bongo" } },
            { "Lamborghini", new[] { "Huracan", "Urus", "Revuelto", "Aventador" } },
            { "Land Rover", new[] { "Range Rover", "Range Rover Sport", "Range Rover Velar", "Range Rover Evoque", "Defender", "Discovery", "Discovery Sport" } },
            { "Lexus", new[] { "IS", "ES", "LS", "UX", "NX", "RX", "RZ", "LX" } },
            { "Lincoln", new[] { "Navigator", "Aviator", "Nautilus", "Corsair" } },
            { "Lotus", new[] { "Emira", "Eletre", "Evija" } },
            { "Maserati", new[] { "Ghibli", "Quattroporte", "Levante", "Grecale", "GranTurismo", "MC20" } },
            { "Mazda", new[] { "Mazda2", "Mazda3", "Mazda6", "CX-3", "CX-30", "CX-5", "CX-60", "CX-90", "MX-5" } },
            { "McLaren", new[] { "720S", "750S", "Artura", "GT" } },
            { "Mercedes-Benz", new[] { "A180", "A200", "B180", "C200", "E200", "E300", "S400", "CLA 200", "GLA 200", "GLB 200", "GLC 200", "GLE 350", "G 63 AMG", "EQE", "EQS", "Vito", "Sprinter", "Citan" } },
            { "MG", new[] { "ZS", "ZS EV", "HS", "MG4", "Marvel R", "Cyberster" } },
            { "Mini", new[] { "Cooper", "Cooper S", "Cooper SE", "Countryman", "Clubman" } },
            { "Mitsubishi", new[] { "Space Star", "Lancer", "ASX", "Eclipse Cross", "Outlander", "L200", "Pajero" } },
            { "Nissan", new[] { "Micra", "Sentra", "Altima", "Juke", "Qashqai", "X-Trail", "Ariya", "GT-R", "Navara" } },
            { "Opel", new[] { "Corsa", "Astra", "Insignia", "Mokka", "Crossland", "Grandland", "Combo", "Vivaro", "Zafira", "Movano" } },
            { "Peugeot", new[] { "208", "308", "408", "508", "2008", "3008", "5008", "Rifter", "Partner", "Expert", "Traveller", "Boxer" } },
            { "Polestar", new[] { "Polestar 2", "Polestar 3", "Polestar 4" } },
            { "Porsche", new[] { "911 Carrera", "718 Cayman", "718 Boxster", "Taycan", "Panamera", "Macan", "Cayenne" } },
            { "Renault", new[] { "Clio", "Megane", "Taliant", "Captur", "Austral", "Koleos", "Kadjar", "Rafale", "Zoe", "Megane E-Tech", "Kangoo", "Express", "Trafic", "Master" } },
            { "Rolls-Royce", new[] { "Phantom", "Ghost", "Cullinan", "Spectre" } },
            { "Seat", new[] { "Ibiza", "Leon", "Arona", "Ateca", "Tarraco" } },
            { "Skoda", new[] { "Fabia", "Scala", "Octavia", "Superb", "Kamiq", "Karoq", "Kodiaq", "Enyaq" } },
            { "Smart", new[] { "Fortwo", "Forfour", "Hashtag 1", "Hashtag 3" } },
            { "SsangYong", new[] { "Torres", "Torres EVX", "Korando", "Tivoli", "Rexton", "Musso Grand" } },
            { "Subaru", new[] { "Impreza", "Legacy", "Crosstrek", "XV", "Forester", "Outback", "Solterra", "WRX" } },
            { "Suzuki", new[] { "Swift", "Baleno", "Ignis", "Vitara", "S-Cross", "Jimny" } },
            { "Tesla", new[] { "Model 3", "Model Y", "Model S", "Model X", "Cybertruck" } },
            { "Togg", new[] { "T10X V1", "T10X V2", "T10F" } },
            { "Toyota", new[] { "Corolla", "Corolla Cross", "Yaris", "Yaris Cross", "C-HR", "Camry", "Supra", "Prius", "RAV4", "Highlander", "Land Cruiser", "Hilux", "Proace City", "Proace Cargo" } },
            { "Volkswagen", new[] { "Polo", "Golf", "Passat", "Jetta", "Arteon", "Taigo", "T-Cross", "T-Roc", "Tiguan", "Touareg", "ID.4", "ID.Buzz", "Amarok", "Caddy", "Transporter", "Caravelle", "Crafter" } },
            { "Volvo", new[] { "S60", "S90", "V60", "V90 Cross Country", "XC40", "XC60", "XC90", "EX30", "EX90" } }
        };

        // Otomatik tamamlama için örnek yaygın kişi adları ve soyadları
        private static readonly string[] _commonFirstNames = new[]
        {
            "Ahmet", "Mehmet", "Arda", "Mustafa", "Ali", "Hüseyin", "Hasan", "İbrahim", "İsmail", "Osman",
            "Yusuf", "Murat", "Ömer", "Ramazan", "Halil", "Süleyman", "Abdullah", "Mahmut", "Salih", "Kemal",
            "Recep", "Sinan", "Metin", "Adem", "Fatih", "Hakan", "Serkan", "Gökhan", "Burak", "Emre",
            "Tolga", "Kaan", "Kerem", "Barış", "Can", "Cem", "Deniz", "Ege", "Eren", "Furkan",
            "Mert", "Oğuz", "Onur", "Orhan", "Uğur", "Volkan", "Yasin", "Zafer", "Zeynep", "Elif",
            "Fatma", "Ayşe", "Emine", "Hatice", "Merve", "Özlem", "Esra", "Büşra", "Seda", "Gül",
            "Canan", "Derya", "Ebru", "Filiz", "Gamze", "Gizem", "Hande", "İrem", "Kübra", "Lale",
            "Melike", "Melek", "Nazlı", "Nehir", "Nur", "Pınar", "Rabia", "Selin", "Sevgi", "Sibel",
            "Simge", "Şeyma", "Tuğba", "Yasemin", "Yelda", "Defne", "Ece", "Azra", "Aslı", "Ceren"
        };

        private static readonly string[] _commonLastNames = new[]
        {
            "Yılmaz", "Kaya", "Demir", "Çelik", "Şahin", "Yıldız", "Yıldırım", "Öztürk", "Aydin", "Özdemir",
            "Arslan", "Doğan", "Kılıç", "Aslan", "Çetin", "Kara", "Koç", "Kurt", "Özkan", "Şimşek",
            "Polat", "Özcan", "Korkmaz", "Çakır", "Erdoğan", "Yavuz", "Can", "Acar", "Şen", "Aksoy",
            "Güler", "Yalçın", "Güneş", "Bozkurt", "Bulut", "Keskin", "Ünal", "Turan", "Gül", "Avcı",
            "Işık", "Kaplan", "Tekin", "Köse", "Taş", "Aktaş", "Sarı", "Ateş", "Uçar", "Yenener",
            "Karakaş", " Karahan", "Soylu", "peker", "Duman", "Eren", "Gündüz", "Cengiz", "Mutlu", "aktürk"
        };

        public static string[] GetAllBrands()
        {
            return _brandModels.Keys.OrderBy(b => b).ToArray();
        }

        public static string[] GetCommonFirstNames()
        {
            return _commonFirstNames.OrderBy(n => n).ToArray();
        }

        public static string[] GetCommonLastNames()
        {
            return _commonLastNames.Select(n => n.Trim()).OrderBy(n => n).ToArray();
        }

        public static string[] GetModelsForBrand(string brand)
        {
            if (string.IsNullOrWhiteSpace(brand))
                return new string[0];

            string[] models;
            if (_brandModels.TryGetValue(brand.Trim(), out models))
                return models;

            return new string[0];
        }

        public static bool TryGetCanonicalBrand(string inputBrand, out string canonicalBrand)
        {
            canonicalBrand = null;
            if (string.IsNullOrWhiteSpace(inputBrand))
                return false;

            string trimmed = inputBrand.Trim();
            foreach (string key in _brandModels.Keys)
            {
                if (string.Equals(key, trimmed, StringComparison.OrdinalIgnoreCase))
                {
                    canonicalBrand = key;
                    return true;
                }
            }
            return false;
        }

        public static bool TryGetCanonicalModel(string brand, string inputModel, out string canonicalModel)
        {
            canonicalModel = null;
            if (string.IsNullOrWhiteSpace(brand) || string.IsNullOrWhiteSpace(inputModel))
                return false;

            string[] models;
            if (!_brandModels.TryGetValue(brand.Trim(), out models))
                return false;

            string trimmedModel = inputModel.Trim();
            foreach (string m in models)
            {
                if (string.Equals(m, trimmedModel, StringComparison.OrdinalIgnoreCase))
                {
                    canonicalModel = m;
                    return true;
                }
            }
            return false;
        }
    }
}
