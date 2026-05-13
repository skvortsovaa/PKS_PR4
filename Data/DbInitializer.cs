using TouristGuide.Models;

namespace TouristGuide.Data
{
    public static class DbInitializer
    {
        public static void Seed(ApplicationDbContext context)
        {

            if (context.Cities.Any())
            {
                return;
            }

            var moscow = new City
            {
                Name = "Москва",
                Region = "Центральный федеральный округ",
                Population = 13000000,
                History = "Москва — столица России, крупнейший город страны и важный политический, культурный и экономический центр.",
                PhotoUrl = "/images/moscow.jpg",
                CoatOfArmsUrl = "/images/moscow_gerb.png"
            };

            var spb = new City
            {
                Name = "Санкт-Петербург",
                Region = "Северо-Западный федеральный округ",
                Population = 5600000,
                History = "Санкт-Петербург — город на Неве, основанный Петром I. Известен архитектурой, музеями и историческим центром.",
                PhotoUrl = "/images/spb.jpg",
                CoatOfArmsUrl = "/images/spb_gerb.png"
            };

            var kazan = new City
            {
                Name = "Казань",
                Region = "Республика Татарстан",
                Population = 1300000,
                History = "Казань — один из древнейших городов России, крупный культурный и образовательный центр.",
                PhotoUrl = "/images/kazan.jpg",
                CoatOfArmsUrl = "/images/kazan_gerb.png"
            };

            context.Cities.AddRange(moscow, spb, kazan);
            context.SaveChanges();

            var attractions = new List<Attraction>
            {
                new Attraction
                {
                    Name = "Красная площадь",
                    ShortDescription = "Главная площадь Москвы.",
                    History = "Красная площадь является одним из самых известных исторических мест России.",
                    PhotoUrl = "/images/red_square.jpg",
                    OpeningHours = "Круглосуточно",
                    Price = 0,
                    CityId = moscow.Id
                },
                new Attraction
                {
                    Name = "Московский Кремль",
                    ShortDescription = "Исторический и архитектурный комплекс в центре Москвы.",
                    History = "Кремль является официальной резиденцией Президента России и важным памятником истории.",
                    PhotoUrl = "/images/kremlin.jpg",
                    OpeningHours = "10:00 - 17:00",
                    Price = 700,
                    CityId = moscow.Id
                },
                new Attraction
                {
                    Name = "Эрмитаж",
                    ShortDescription = "Один из крупнейших музеев мира.",
                    History = "Эрмитаж расположен в Санкт-Петербурге и хранит огромную коллекцию произведений искусства.",
                    PhotoUrl = "/images/hermitage.jpg",
                    OpeningHours = "11:00 - 18:00",
                    Price = 500,
                    CityId = spb.Id
                },
                new Attraction
                {
                    Name = "Казанский Кремль",
                    ShortDescription = "Исторический комплекс в центре Казани.",
                    History = "Казанский Кремль включён в список объектов Всемирного наследия ЮНЕСКО.",
                    PhotoUrl = "/images/kazan_kremlin.jpg",
                    OpeningHours = "Круглосуточно",
                    Price = 0,
                    CityId = kazan.Id
                }
            };

            context.Attractions.AddRange(attractions);
            context.SaveChanges();
        }
    }
}