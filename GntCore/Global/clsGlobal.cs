using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Imaging;
using System.Windows.Media;
using BL_Core;

namespace GntCore.Global
{
    class clsGlobal
    {
        //Create Image Copy 

        //For next step should i add it to Config  
        static string _FolderPath = "C:/GNTCore/People/Images/";

        static public  ImageSource LoadImageWithoutLock(ref string imagePath)
        {
            byte[] imageBytes = File.ReadAllBytes(imagePath);
            using (var ms = new MemoryStream(imageBytes))
            {
                var bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.CacheOption = BitmapCacheOption.OnLoad; // Important: load into memory
                bitmap.StreamSource = ms;
                bitmap.EndInit();
                bitmap.Freeze(); // Optional: make it cross-thread safe
                return bitmap;
            }
        }


        static public bool CreateLocalImage(ref string CurrentImagePath)
        {
            if(!File.Exists(CurrentImagePath))
            {
                MessageBox.Show("File with this path not exists","Not Found",MessageBoxButton.OK,MessageBoxImage.Error);
                return false;
            }

            FileInfo CurrentImageDetails = new FileInfo(CurrentImagePath);
           
           string NewFileName =string.Concat(Guid.NewGuid().ToString(), CurrentImageDetails.Extension);

            if (!Directory.Exists(_FolderPath)) 
            { 
                //Cretae Directory 
                Directory.CreateDirectory(_FolderPath); 

            }

            NewFileName = _FolderPath + NewFileName; 

            File.Copy(CurrentImagePath, NewFileName, true);

            CurrentImagePath = NewFileName;

            return true;
        }

        public static clsUsers CurrentUser {  get; set; } 



    }
}
