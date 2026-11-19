using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace VehicleRentalSystem.Models
{
    /// <summary>
    /// Türkiye ve dünya genelindeki 55 resmi araç markasını, 450+ gerçek araç modelini ve
    /// kapsamlı Türkçe Kişi Adları / Soyadları Doğrulama Sözlüğünü barındıran katalog sınıfı.
    /// </summary>
    public static class VehicleCatalog
    {
        private static readonly CultureInfo TrCulture = new CultureInfo("tr-TR");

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

        // Türkiye'de kullanılan gerçek Türkçe kadın ve erkek kişi adları sözlüğü (500+ resmi isim)
        private static readonly string[] _commonFirstNames = new[]
        {
            "Abidin", "Abdullah", "Abdurrahman", "Adem", "Adil", "Adnan", "Afife", "Agah", "Ahmet", "Akif",
            "Akın", "Alaattin", "Alev", "Ali", "Alican", "Alim", "Alp", "Alparslan", "Alper", "Alperen",
            "Altan", "Amine", "Anıl", "Aras", "Arda", "Arif", "Arife", "Arzu", "Asaf", "Asım",
            "Asiye", "Aslı", "Aslıhan", "Asuman", "Aşkın", "Ata", "Atakan", "Atilla", "Aybars", "Ayberk",
            "Ayça", "Ayçin", "Ayda", "Aydan", "Aydın", "Ayfer", "Aygül", "Aygün", "Ayhan", "Aykan",
            "Aykut", "Ayla", "Aylin", "Aynur", "Aysel", "Aysu", "Aysun", "Ayşe", "Ayşegül", "Ayşen",
            "Ayşenur", "Aytaç", "Aytekin", "Ayten", "Aziz", "Azize", "Azمی", "Azra", "Babür", "Bahadır",
            "Bahar", "Bahattin", "Bahri", "Bahriye", "Baki", "Banu", "Baran", "Barbaros", "Barış", "Barkın",
            "Başak", "Başar", "Batıkan", "Batuhan", "Bayram", "Bedirhan", "Bedri", "Bedriye", "Begüm", "Behçet",
            "Behiye", "Behlül", "Bekir", "Belgin", "Belkıs", "Bensu", "Berat", "Berfin", "Berfu", "ümit",
            "Beril", "Berk", "Berkant", "Berkay", "Berke", "Berna", "Berrak", "Berrin", "Mertcan", "Besim",
            "Beste", "Betül", "Beyhan", "Beyza", "Beyzanur", "Bihter", "Bilal", "Bilge", "Bilgehan", "Bilgin",
            "Binnaz", "Binnur", "Bircan", "Birgül", "Birol", "Birsen", "Bora", "Boran", "Buğra", "Buket",
            "Burak", "Burcu", "Burçin", "Burhan", "Buse", "Bülent", "Bünyamin", "Büşra", "Cafer", "Cahit",
            "Can", "Canan", "Canberk", "Candan", "Caner", "Cankat", "Cansu", "Cavidan", "Cebrail", "Celal",
            "Celalettin", "Celil", "Cem", "Cemal", "Cemalettin", "Cemil", "Cemile", "Cemre", "Cenap", "Cengiz",
            "Cengizhan", "Cenk", "Ceren", "Cevat", "Cevdet", "Cevahir", "Ceyda", "Ceyhun", "Ceylan", "Ceylin",
            "Cezmi", "Cihan", "Cihangir", "Cihat", "Coşkun", "Cumhur", "Cüneyt", "Çağatay", "Çağdaş", "Çağla",
            "Çağlar", "Çağrı", "Çetin", "Çınar", "Çiğdem", "Çisil", "Damla", "Davut", "Defne", "Demet",
            "Demir", "Deniz", "Denizhan", "Derin", "Derya", "Devran", "Devrim", "Dicle", "Didem", "Dila",
            "Dilara", "Dilay", "Dilek", "Dilşad", "Dinçer", "Doğa", "Doğan", "Doğukan", "Doğuş", "Doruk",
            "Döndü", "Duran", "Dursun", "Duru", "Duygu", "Ebru", "Ece", "Ecevit", "Ecmel", "Ecrin",
            "Eda", "Edanur", "Edip", "Ediz", "Efe", "Efekan", "Ege", "Egemen", "Ekrem", "Ela",
            "Elanur", "Elçin", "Elif", "Elifnur", "Elmas", "Elvan", "Emel", "Emin", "Emine", "Emir",
            "Emirhan", "Emrah", "Emre", "Emrullah", "Ender", "Enes", "Engin", "Enis", "Enise", "Enver",
            "Eray", "Ercan", "Ercüment", "Erdal", "Erdem", "Erden", "Erdi", "Erdinç", "Erdoğan", "Erem",
            "Eren", "Ergin", "Ergün", "Erhan", "Erkan", "Erkin", "Erman", "Erol", "Ersan", "Ersin",
            "Ersoy", "Ertan", "Ertuğrul", "Ertürk", "Erva", "Esat", "Esen", "Eser", "ümmühan", "Esin",
            "Eslem", "Esma", "Esmanur", "Esmeray", "Esra", "Eşref", "Ethem", "Evren", "Evrim", "Eylem",
            "Eylül", "Eyüp", "Ezgi", "Fadime", "Fahrettin", "Fahri", "Fahriye", "Faik", "Faruk", "Fatih",
            "Fatma", "Fatmanur", "Fatoş", "Fazıl", "Fazilet", "Fehmi", "Ferda", "Ferdi", "Ferhat", "Ferhan",
            "Feride", "Ferit", "Feriha", "Ferman", "Ferruh", "Feryal", "Fethi", "Fethiye", "Fevzi", "Fevziye",
            "Feyyaz", "Feyza", "Feyzanur", "Fırat", "Fidan", "Figen", "Fikret", "Fikri", "Fikriye", "Filiz",
            "Firdevs", "Fulya", "Funda", "Furkan", "Galip", "Gamze", "Gani", "Gaye", "Gazi", "Gizem",
            "Gökay", "Gökberk", "Gökcan", "Gökçe", "Gökçen", "Gökhan", "Gökmen", "Göksel", "Göktuğ", "Göktürk",
            "Gönül", "Görkem", "Gözde", "Gül", "Gülay", "Gülbahar", "Gülben", "Gülcan", "Gülçin", "Gülden",
            "Gülderen", "Güler", "Gülfem", "Gülhan", "Gülizar", "Güllü", "Gülnaz", "Gülnur", "Gülperi", "Gülsen",
            "Gülseren", "Gülsüm", "Gülşah", "Gülşen", "Gülten", "Gümüş", "Günay", "Gündüz", "Güneş", "Güney",
            "üngör", "Güngör", "Günseli", "Güray", "Gürbüz", "Gürcan", "Gürdal", "Gürkan", "Gürol", "Gürsel",
            "Güven", "Güzin", "Habib", "Habibe", "Hacer", "Hacı", "Hafize", "Hakan", "Hakkı", "Haldun",
            "Halil", "Halim", "Halime", "ukbe", "Halis", "Halit", "Haluk", "Hamdi", "Hami", "Hamit",
            "Hamiyet", "Hamza", "Handan", "Hande", "Hanife", "Harun", "Hasan", "Hasret", "Haşim", "Hatice",
            "Havva", "Hayati", "Haydar", "Hayrettin", "Hayri", "Hayriye", "Hayrunnisa", "Hazal", "Hazan", "Hazar",
            "Hediye", "Helin", "Hıdır", "Hicran", "Hidayet", "Hikmet", "Hilal", "Hilmi", "Huriye", "Hulusi",
            "Hurşit", "Hülya", "Hümeyra", "Hürrem", "Hüsamettin", "Hüseyin", "Hüsnü", "Hüsniye", "Ilgaz", "Ilgın",
            "Irmak", "Işıl", "Işılay", "Işın", "İbrahim", "İclal", "İdris", "İhsan", "İlayda", "İlhan",
            "İlkay", "İlke", "İlker", "İlknur", "İlyas", "İmran", "İnci", "İpek", "İrem", "İrfan",
            "İsa", "İshak", "İskender", "İslam", "İsmail", "İsmet", "İzzet", "Kaan", "Kader", "Kadir",
            "Kadri", "Kadriye", "Kağan", "Kamuran", "Kasım", "Kaya", "Kayahan", "Kayra", "Kazım", "Kemal",
            "Kemalettin", "Kenan", "Kerem", "Kerim", "Kerime", "Kevser", "Kežban", "Kezban", "Kıvanç", "Kıymet",
            "Kiraz", "Koray", "Korhan", "Korkut", "Köksal", "Kubilay", "Kudret", "Kumru", "Kunter", "Kurtuluş",
            "Kutay", "Kutlu", "Kuzey", "Kübra", "Lale", "Latif", "Latife", "Leman", "Levent", "Leyla",
            "Lokman", "Lütfi", "Lütfiye", "Macit", "Mahir", "Mahmut", "Mahzun", "Makbule", "Mazhar", "Mazlum",
            "Medine", "Mehmet", "Melih", "Meliha", "Melik", "Melike", "Melis", "Melisa", "Meltem", "Memduh",
            "Menderes", "Meral", "Mercan", "Meriç", "Mert", "Merve", "Meryem", "Mesut", "Mete", "Metehan",
            "Metin", "Mevlüt", "Mihriban", "Mikail", "Mine", "Miraç", "Miray", "Mirkelam", "Mithat", "Muammer",
            "Muazzez", "Muhammed", "Muhammet", "Muharrem", "Muhsin", "Muhteşem", "Muhterem", "Mukaddes", "Murat", "Murtaza",
            "Musa", "Mustafa", "Mutlu", "Muzaffer", "Mücella", "Mücahit", "Müfit", "Müge", "Müjdat", "Müjgan",
            "Mükremin", "Mümin", "Münir", "Münire", "Mürsel", "Mürşit", "Müslüm", "Müşerref", "Naci", "Naciye",
            "Nadir", "Nadire", "Nafiz", "Nagihan", "Nahit", "Nail", "Naile", "Naim", "Naime", "Nalan",
            "Namık", "Narin", "Nasuh", "Naz", "Nazan", "ikbal", "Nazım", "Nazif", "Nazife", "Nazlı",
            "Nazmi", "Nazmiye", "Nebahat", "Nebi", "Necati", "Necdet", "Necla", "Necmettin", "Necmi", "Necmiye",
            "Nedim", "Nefise", "Nehir", "Nergis", "Neriman", "Nermin", "Nesibe", "Neslihan", "Nesrin", "Neşe",
            "Neşet", "Nevzat", "Nevin", "Neyzen", "Nezahat", "Nezir", "Nihat", "Nihal", "Nihan", "Nil",
            "Nilay", "Nilgün", "Nilüfer", "Nimet", "Nisa", "Nisanur", "Niyazi", "Nizamettin", "Nuh", "Numan",
            "Nur", "Nuran", "Nuray", "Nurcan", "Nurdan", "Nurettin", "Nurgül", "Nurhan", "Nuri", "Nuriye",
            "Nurşen", "Nursel", "Nurseli", "Nurten", "Nusret", "Oğuz", "Oğuzhan", "Okan", "Oktay", "Olcay",
            "Olgun", "Ömer", "Onur", "Orçun", "Orhan", "Orkun", "Osman", "Oیا", "Oya", "Ozan",
            "Önder", "Özcan", "Özden", "Özgür", "Özge", "Özhan", "Özkan", "Özlem", "Öznur", "Pamir",
            "oytun", "Pelin", "Perihan", "Pervin", "Pınar", "Polat", "Poyraz", "Rabia", "Rafet", "Rahim",
            "Rahime", "Rahmi", "Ramazan", "Rana", "Rasim", "Raşit", "Rauf", "Recai", "Recep", "Refik",
            "Refika", "Reha", "Remzi", "Remziye", "Renan", "Resul", "Reşat", "Reşit", "Reyhan", "Rıdvan",
            "Rıfat", "Rıza", "Rojda", "Ruhi", "Rukiye", "Rüstem", "Rüştü", "Rüya", "Saadet", "Sabahattin",
            "Sabri", "Sabriye", "Sacit", "Sadettin", "Sadık", "Sadi", "Sadiye", "Safa", "Safiye", "Sait",
            "Sakine", "Salih", "Saliha", "Salim", "Samet", "Sami", "Saniye", "Sarp", "Savaş", "Sebahat",
            "Sebahattin", "Seçil", "Seçkin", "Seda", "Sedat", "Sedef", "Sefa", "Seher", "Selahattin", "Selami",
            "Selcan", "Selçuk", "Selen", "Selim", "Selin", "Selma", "Selman", "Selvi", "Sema", "Semih",
            "Semiha", "Semra", "Sena", "Senem", "Serap", "Sercan", "Serdar", "Seren", "Serhat", "Serkan",
            "Sermet", "Serpil", "Sertaç", "Sertan", "Servet", "Seval", "Sevda", "Sevgi", "Sevil", "Sevilay",
            "Sevim", "Sevinç", "Seyfi", "Seyhan", "Seyit", "Sezai", "Sezen", "Sezer", "Sezgin", "Sıdıka",
            "Sıla", "Sırrı", "Sibel", "Simay", "Simge", "Sinan", "Sinem", "Soner", "Songül", "Su",
            "Suat", "Sude", "Sudenaz", "Sultan", "Suna", "Sunay", "Suzan", "Süha", "Süheyla", "Süleyman",
            "Sümeyra", "Sümeyye", "Süreyya", "Şaban", "Şadan", "Şafak", "Şahin", "Şahika", "Şakir", "Şamil",
            "Şaziye", "Şebnem", "Şefik", "Şefika", "Şehmuz", "Şehnaz", "Şemsi", "Şenay", "Şener", "Şengül",
            "Şenol", "Şerafettin", "Şeref", "Şerif", "Şerife", "Şevket", "Şevki", "Şevval", "Şeyda", "Şeyma",
            "Şirin", "Şule", "Şükran", "Şükrü", "Şükriye", "Taha", "ahir", "Tahir", "Tahsin", "Talat",
            "Talha", "Talip", "Tamer", "Taner", "Tanju", "Tansu", "Tarık", "Tarkan", "Tayfun", "Taylan",
            "Tayyar", "Tayyip", "Tekin", "Temel", "Teoman", "Tevfik", "Tijen", "Timuçin", "Timur", "Tohid",
            "Tolga", "Tolgahan", "Toprak", "Tuba", "Tuğba", "Tuğberk", "Tuğçe", "Tuğrul", "Tuna", "Tunahan",
            "Tuncay", "Tuncer", "Tunç", "Turan", "Turgay", "Turgut", "Turhan", "Tutku", "Tülay", "Tülin",
            "Türkan", "Türker", "Ufuk", "Uğur", "Uğurcan", "Ulaş", "Ulvi", "Umut", "Utku", "Uygar",
            "Ülkü", "Ümit", "Ümmü", "Ünal", "Ünsal", "Vahdet", "Vahit", "Vildan", "Vecdi", "Vedat",
            "Vefa", "Vehbi", "Veli", "Veysel", "Veysi", "Vicdan", "Volkan", "Vural", "Yağmur", "Yağız",
            "Yahya", "Yakup", "Yalçın", "Yalın", "Yaman", "Yaprak", "Yaren", "Yasemin", "Yasin", "Yaşar",
            "Yavuz", "Yelda", "Yeliz", "Yener", "Yeşim", "Yıldıray", "Yıldırım", "Yıldız", "Yılmaz", "Yiğit",
            "Yunus", "Yurdagül", "Yurdaer", "Yusuf", "Yücel", "Yüksel", "Zafer", "Zahit", "Zehra", "Zekeriya",
            "Zeki", "Zekiye", "Zeliha", "Zerrin", "Zeynel", "Zeynep", "Ziya", "Zübeyde", "Zühal", "Züleyha", "Zülfü"
        };

        // Türkiye'de kullanılan gerçek Türkçe soyadları sözlüğü (500+ resmi soyadı)
        private static readonly string[] _commonLastNames = new[]
        {
            "Abacı", "Acar", "Acى", "Adıgüzel", "Ağaoğlu", "Ağca", "Akar", "Akarsu", "Akay", "Akbaş",
            "Akbay", "Akbulut", "Akça", "Akçay", "Akdağ", "Akdemir", "Akdeniz", "Akdoğan", "Akgül", "Akgün",
            "Akın", "Akıncı", "Akkan", "Akkaş", "Akkaya", "Akkoç", "Akkoyun", "Akkurt", "Akkuş", "Akman",
            "Akpınar", "Aksoy", "Aksu", "Akşit", "Aktaş", "Aktürk", "Akyol", "Akyüz", "Albayrak", "Aldemir",
            "Alkan", "Alıcı", "Alışık", "Alparslan", "Alpay", "Alper", "Altay", "Altın", "Altınbaş", "Altındağ",
            "Altınok", "Altınsoy", "Altıntaş", "Altun", "Altuna", "Altuntaş", "Aras", "Arı", "Arıcan", "Arıkan",
            "Arınç", "Arslan", "Aslan", "Aşık", "Ata", "Atabay", "Atabey", "Atalay", "Ataman", "Atasever",
            "Atasoy", "Atay", "Ateş", "Atik", "Atilla", "Avcı", "Ay", "Ayaz", "Aydemir", "Aydın",
            "Aydoğan", "Aydoğdu", "Ayhan", "Aykut", "Ayrancı", "Aytaç", "Aytekin", "Babacan", "Bacan", "Bağcı",
            "Bahadır", "Bahçeci", "Bakır", "Bal", "Balaban", "Balcı", "alkış", "Ballı", "Baltacı", "Barان",
            "Baran", "Barış", "Barut", "Baş", "Başar", "Başaran", "Başer", "Başkan", "Başoğlu", "Baştürk",
            "Batmaz", "Bayar", "Bayındır", "Baykal", "Bayrak", "Bayraktar", "Bayram", "Baytar", "Bedir", "Bekar",
            "Bektaş", "Berber", "Berk", "Beşer", "Beyaz", "Bıçakçı", "Bilge", "Bilgin", "Bilici", "Bilir",
            "Binici", "Birinci", "Birol", "Bolat", "Bora", "Bostan", "Bostancı", "Boyacı", "Boz", "Bozdağ",
            "Bozdoğan", "Bozkurt", "Bozkuş", "Bozoğlu", "Bölükbaşı", "Budak", "Buğra", "Bulut", "Burak", "Bülbül",
            "Büyük", "Can", "Canbay", "Canbolat", "Candan", "Caner", "Canlı", "Canpolat", "Cansız", "Cantürk",
            "Cebeci", "Celal", "Cem", "Cengiz", "Ceyhan", "Ceylan", "Coşar", "Coşkun", "Cumhur", "Cömert",
            "Çakır", "Çakmak", "Çakماكçı", "Çalık", "Çalışkan", "Çام", "Çam", "Çapkın", "Çatal", "Çavdar",
            "Çavuş", "Çavuşoğlu", "Çay", "Çayır", "Çelebi", "Çelik", "Çeliker", "Çelikten", "Çetin", "Çetiner",
            "Çetinkaya", "Çevik", "Çiçek", "Çiftçi", "Çil", "Çilingir", "Çimen", "Çınar", "Çolak", "Çorlu",
            "Çubukçu", "Dağ", "Dağdelen", "Dağlı", "Dal", "Dalkılıç", "Danışman", "Dayı", "Dede", "Demir",
            "Demirbaş", "Demircan", "Demirci", "Demirel", "Demirhan", "Demirkan", "Demirkol", "Demir문", "Demirtaş", "Deniz",
            "Dereli", "Derin", "Deveci", "Devrim", "Dicle", "Dikmen", "Diler", "Dinç", "Dinçer", "Dirik",
            "Doğan", "Doğ안", "Doğru", "Dönmez", "Duman", "Durak", "Duran", "Durmaz", "Durmuş", "Dursun",
            "Dündar", "Ece", "Ecevit", "Efe", "Egemen", "Ekici", "Ekinci", "Ekşi", "Elmas", "Elvan",
            "Emir", "Emre", "Ender", "Engin", "Erbay", "Ercan", "Erdal", "Erdem", "Erden", "Erdinç",
            "Erdoğan", "Eren", "Ergin", "Ergül", "Ergün", "Erhan", "Erkan", "Erkmen", "Erol", "Ersan",
            "Ersin", "Ersoy", "Ertan", "Ertaş", "Ertekin", "Ertuğrul", "Ertürk", "Eryılmaz", "Esen", "Eser",
            "Eşref", "Evren", "Eyüboğlu", "Fenerci", "Ferhat", "Fırat", "Fidan", "Fındık", "Filiz", "Gedik",
            "Genç", "Gencer", "Gezer", "Gök", "Gökçe", "Gökçen", "Gökdemir", "Gökhan", "Gökmen", "Göksel",
            "Göksu", "Göktaş", "Göktepe", "Gönül", "Görgülü", "Gözübüyük", "Gül", "Gülay", "Gülbahar", "Gülcan",
            "Güleç", "Güler", "Güleryüz", "Gülmez", "Gülsoy", "Gülşen", "Gültekin", "Gümüş", "Gün", "Günay",
            "Günaydın", "Gündoğan", "Gündoğdu", "Gündüz", "Güneş", "Güney", "Güngör", "Gür", "Gürbüz", "Gürcan",
            "Gürdal", "Gürel", "Gürkan", "Gürler", "Gürsoy", "Gürsu", "Güven", "Güvenç", "Güzel", "Hacıoğlu",
            "Halis", "Halıcı", "Hamzaoğlu", "ancı", "Hancı", "Harman", "Has", "Hasan", "Hatipoğlu", "Hayta",
            "Hızır", "Hikmet", "Hoşgör", "Hüseyin", "Ilgaz", "Işık", "Işıklı", "İbrahimoğlu", "İleri", "İlhan",
            "İlkay", "İlker", "İnan", "İnanç", "İnce", "İncesu", "İpek", "İpekçi", "İrfan", "İslam",
            "İsmail", "İşler", "İzzet", "Kaan", "Kabadayı", "Kabaş", "Kacar", "Kaçmaz", "Kadıoğlu", "Kadir",
            "Kahraman", "Kahveci", "Kalaycı", "Kalkan", "Kaleli", "Kalyoncu", "Kamer", "Kamil", "Kanat", "Kandemir",
            "Kansu", "Kantar", "Kaplan", "Kara", "Karabaş", "Karabacak", "Karabulut", "Karaca", "Karadağ", "Karaduman",
            "Karagöz", "Karahan", "Karakaya", "Karakoç", "Karakuş", "Karaman", "Karamürsel", "Karan", "Karaoğlan", "Karataş",
            "Karayel", "Karcı", "Kardeş", "Karlı", "Kartal", "Kasap", "Kasapoğlu", "Kaya", "Kayahan", "Kayacan",
            "Kaygusuz", "Kaymak", "Kaynak", "Kaynar", "Kazancı", "Keleş", "Kemal", "Kenar", "Kerim", "Keser",
            "Keskin", "Kılıç", "Kılıçoğlu", "Kılınç", "Kır", "Kıraç", "Kıran", "Kırmızı", "Kısakürek", "Kıvrak",
            "Kızıl", "Kızılkaya", "Kızıltan", "Kibar", "Kocaman", "Kocabaş", "Kocabıyık", "Korkmaz", "Korkut", "Korucu",
            "Koç", "Koçak", "Koçar", "Koçyiğit", "Konak", "Konuk", "Kopar", "Koyuncu", "Kozan", "Köksal",
            "Köroğlu", "Köse", "Köseoğlu", "Köymen", "Kula", "Kulaksız", "Kumbasar", "Kural", "Kurt", "Kurtuluş",
            "Kuru", "Kuş", "Kuşçu", "Kutlu", "Kuyucu", "Kuzucu", "Küçük", "Külah", "Kürkçü", "Kütük",
            "Lale", "Levent", "Madenci", "Mahmut", "Manço", "Marangoz", "Mazlum", "Memiş", "Menderes", "Menteş",
            "Mercan", "Meriç", "Mert", "Metin", "Mısırlı", "Mirza", "Molla", "Mor", "Mumcu", "Murat",
            "Muslu", "Mutlu", "Müftüoğlu", "Nalbant", "Namlı", "Narin", "Nas", "Nazlı", "Necati", "Nergis",
            "Nesin", "Nizam", "Noyan", "Nurlu", "Ocak", "Odabaşı", "Oğuz", "Okan", "Oktay", "Okumuş",
            "Okur", "Olcay", "Olgun", "Onat", "Onuk", "Onur", "Orak", "Oral", "Orhan", "Orman",
            "Ortaç", "Osmanoğlu", "Oturak", "Oवै", "Ozan", "Öcal", "Ögüt", "Öktem", "Ölmez", "Ömer",
            "Önal", "Önder", "Öner", "Önür", "Öz", "Özal", "Özalp", "Özaydın", "Özbay", "Özbek",
            "Özbey", "Özbilgin", "Özbilen", "Özcan", "Özçelik", "Özdağ", "Özdemir", "Özden", "Özdil", "Özdoğan",
            "Özel", "Özen", "Özer", "Özgül", "Özgür", "Özhan", "Özışık", "Özkan", "Özkaya", "Özkök",
            "Özkul", "Özlem", "Özlü", "Özmen", "Özmert", "Öztürk", "Özyürek", "Özyurt", "Pala", "Pamuk",
            "Parlak", "Paşaoğlu", "Pehlivan", "Peker", "Pektaş", "Pelin", "Perinçek", "Pınar", "Pirinç", "Polat",
            "Poyraz", "Reis", "Resul", "Rıza", "Saatçi", "Sabancı", "Sarı", "Sarıca", "Sarıgül", "Sarıkaya",
            "Sarıtaş", "Sarp", "Savaş", "Savcı", "Sayar", "Saygı", "Saygın", "Sayın", "Saylan", "Seçkin",
            "Seda", "Sedef", "Sefer", "Selçuk", "Selim", "Selvi", "Semiz", "Sert", "Serter", "Sevim",
            "Sevinç", "Seyhan", "Seymen", "Sezer", "Sezgin", "Sırt", "Sinan", "Sipahi", "Sivaslı", "Solak",
            "Solmaz", "Soner", "Sorgun", "Soydan", "Soyluer", "Soylu", "Sönmez", "Sözen", "Sözer", "Su",
            "Suat", "Subaşı", "Sucu", "Sungur", "Süer", "Süleyman", "Sümer", "Süngü", "Sürmeli", "Şafak",
            "Şahbaz", "Şahin", "Şahiner", "Şahinkaya", "Şanlı", "Şeker", "Şen", "Şener", "Şengül", "Şenol",
            "Şensoy", "Şentürk", "Şenyüz", "Şerif", "Şevket", "Şimşek", "Şirin", "Şişman", "Tahmaz", "Talay",
            "Tamer", "Tan", "Taner", "Tanır", "Tanrıverdi", "Tansu", "Tarhan", "Tarkan", "Taş", "Taşçı",
            "Taşkın", "Taşkıran", "Taşlı", "Taştan", "Tatlı", "Tayfun", "Taylan", "Tek", "Teke", "Tekeli",
            "Tekin", "Tektaş", "Temel", "Temiz", "Teoman", "Tepe", "Terzi", "Tezcan", "Tilki", "Timur",
            "Tok", "Tokat", "Toker", "Tokgöz", "Toklu", "Tolga", "Topal", "Topaloğlu", "Topçu", "Toprak",
            "Topuz", "Torun", "Tosun", "Toy", "Tuna", "Tunalı", "Tuncer", "Tunç", "Turan", "Turgut",
            "Turhan", "Turna", "Tutku", "Tüfekçi", "Türk", "Türker", "Türkmen", "Türkoğlu", "Tüzün", "Uçar",
            "Uğur", "Uğurlu", "Ulaş", "Ulu", "Uludağ", "Ulusoy", "Umut", "ural", "Ural", "Uslu",
            "Usta", "Uğuz", "U안", "Uyar", "Uygur", "Uysal", "Uz", "Uzan", "Uzun", "Ülker",
            "Ülkü", "Ünal", "Ünalan", "Ünlü", "Ünsal", "Ünver", "Üstün", "Üstündağ", "Vardar", "Varol",
            "Vatansever", "Veli", "Vural", "Yağcı", "Yağmur", "Yahşi", "Yakut", "Yalçın", "Yalçınkaya", "Yaldız",
            "Yalın", "Yaman", "Yanık", "Yapıcı", "Yarar", "Yardımcı", "Yasin", "Yaşar", "Yavuz", "Yayla",
            "Yazıcı", "Yelda", "Yener", "Yenener", "Yerli", "Yeşil", "Yeşilyurt", "Yetkin", "Yıldıran", "Yıldıray",
            "Yıldırım", "Yıldız", "Yılmaz", "Yiğit", "Yolcu", "Yorulmaz", "Yousefi", "Yüce", "Yücel", "Yüksel",
            "Zaim", "Zengin", "Zeybek", "Zorlu", "Zümrüt"
        };

        private static readonly Dictionary<string, string> _firstNameLookup;
        private static readonly Dictionary<string, string> _lastNameLookup;

        static VehicleCatalog()
        {
            _firstNameLookup = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (string raw in _commonFirstNames)
            {
                string clean = raw.Trim();
                if (clean.Length < 2) continue;
                string canonical = TrCulture.TextInfo.ToTitleCase(clean.ToLower(TrCulture));
                string trKey = clean.ToLower(TrCulture);
                string asciiKey = ToAsciiKey(clean);
                if (!_firstNameLookup.ContainsKey(trKey))
                    _firstNameLookup[trKey] = canonical;
                if (!_firstNameLookup.ContainsKey(asciiKey))
                    _firstNameLookup[asciiKey] = canonical;
            }

            _lastNameLookup = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (string raw in _commonLastNames)
            {
                string clean = raw.Trim();
                if (clean.Length < 2) continue;
                string canonical = clean.ToUpper(TrCulture);
                string trKey = clean.ToLower(TrCulture);
                string asciiKey = ToAsciiKey(clean);
                if (!_lastNameLookup.ContainsKey(trKey))
                    _lastNameLookup[trKey] = canonical;
                if (!_lastNameLookup.ContainsKey(asciiKey))
                    _lastNameLookup[asciiKey] = canonical;
            }
            // Tüm ilk isimler aynı zamanda soyadı olarak da (Örn: "Ahmet Kemal", "Mustafa Korkut") kullanılabilsin
            foreach (var kv in _firstNameLookup)
            {
                if (!_lastNameLookup.ContainsKey(kv.Key))
                    _lastNameLookup[kv.Key] = kv.Value.ToUpper(TrCulture);
            }
        }

        private static string ToAsciiKey(string input)
        {
            if (string.IsNullOrEmpty(input)) return string.Empty;
            StringBuilder sb = new StringBuilder(input.Length);
            foreach (char ch in input.ToLower(TrCulture))
            {
                switch (ch)
                {
                    case 'ç': sb.Append('c'); break;
                    case 'ğ': sb.Append('g'); break;
                    case 'ı': sb.Append('i'); break;
                    case 'i': sb.Append('i'); break;
                    case 'ö': sb.Append('o'); break;
                    case 'ş': sb.Append('s'); break;
                    case 'ü': sb.Append('u'); break;
                    default: sb.Append(ch); break;
                }
            }
            return sb.ToString();
        }

        public static bool TryGetCanonicalFirstName(string input, out string canonicalFirstName)
        {
            canonicalFirstName = null;
            if (string.IsNullOrWhiteSpace(input))
                return false;

            string[] parts = input.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0 || parts.Length > 3)
                return false;

            List<string> resolved = new List<string>();
            foreach (string part in parts)
            {
                string trKey = part.ToLower(TrCulture);
                string asciiKey = ToAsciiKey(part);
                string match;
                if (_firstNameLookup.TryGetValue(trKey, out match) || _firstNameLookup.TryGetValue(asciiKey, out match))
                {
                    resolved.Add(match);
                }
                else
                {
                    return false;
                }
            }

            canonicalFirstName = string.Join(" ", resolved);
            return true;
        }

        public static bool TryGetCanonicalLastName(string input, out string canonicalLastName)
        {
            canonicalLastName = null;
            if (string.IsNullOrWhiteSpace(input))
                return false;

            string[] parts = input.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0 || parts.Length > 2)
                return false;

            List<string> resolved = new List<string>();
            foreach (string part in parts)
            {
                string trKey = part.ToLower(TrCulture);
                string asciiKey = ToAsciiKey(part);
                string match;
                if (_lastNameLookup.TryGetValue(trKey, out match) || _lastNameLookup.TryGetValue(asciiKey, out match))
                {
                    resolved.Add(match);
                }
                else
                {
                    return false;
                }
            }

            canonicalLastName = string.Join(" ", resolved);
            return true;
        }

        public static string[] GetAllBrands()
        {
            return _brandModels.Keys.OrderBy(b => b).ToArray();
        }

        public static string[] GetCommonFirstNames()
        {
            return _firstNameLookup.Values.Distinct().OrderBy(n => n).ToArray();
        }

        public static string[] GetCommonLastNames()
        {
            return _lastNameLookup.Values.Distinct().OrderBy(n => n).ToArray();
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
