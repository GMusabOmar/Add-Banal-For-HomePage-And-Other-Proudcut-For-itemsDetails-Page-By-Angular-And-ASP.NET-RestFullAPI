using workSpace.Module;

namespace workSpace.DataLayer
{
    public class clsDataLayer
    {
        public static List<clsModule> GetAllData()
        {
            string ImagePath = "http://localhost:5075/images/";
            int Count = 0;
            List<clsModule> Data = new List<clsModule>()
            {
                new clsModule {ID = ++Count, Name = "Hp", Price = 1000, Image = (ImagePath + "Laptops.png")},
                new clsModule {ID = ++Count, Name = "MSI", Price = 1200, Image = (ImagePath + "Hp1.jpg")},
                new clsModule {ID = ++Count, Name = "Lenovo", Price = 1400, Image = (ImagePath + "Hp2.jpg")},
                new clsModule {ID = ++Count, Name = "Acer", Price = 1600, Image = (ImagePath + "Hp3.webp")},
                new clsModule {ID = ++Count, Name = "Asus ", Price = 1800, Image = (ImagePath + "Hp4.webp")},
                new clsModule {ID = ++Count, Name = "Gigabyte ", Price = 2000, Image = (ImagePath + "Hp5.webp")},
                new clsModule {ID = ++Count, Name = "Apple", Price = 4000, Image = (ImagePath + "Hp6.webp")},
                new clsModule {ID = ++Count, Name = "Microsoft ", Price = 5000, Image = (ImagePath + "Hp7.jpg")},
                new clsModule {ID = ++Count, Name = "Huawei", Price = 8000, Image = (ImagePath + "Hp8.webp")},
                new clsModule {ID = ++Count, Name = "Dell", Price = 9000, Image = (ImagePath + "Hp9.webp")},
            };
            return Data;
        }
        public static clsModule? GetDataByID(int id)
        {
            return GetAllData().FirstOrDefault(find => find.ID == id);
        }
        public static List<clsSlider> GetAllSlider()
        {
            string ImagePath = "http://localhost:5075/Slider_img/";
            List<clsSlider> Data = new() {
                new clsSlider {Image = ImagePath + "Banal1.jpg"},
                new clsSlider {Image = ImagePath + "Banal2.jpg"},
                new clsSlider {Image = ImagePath + "Banal3.jpg"},
                new clsSlider {Image = ImagePath + "Banal4.jpg"},
            };
            return Data;
        }
    }
}
