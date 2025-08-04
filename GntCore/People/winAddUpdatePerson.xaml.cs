using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using BL_Core;
using DAL_Core;
using GntCore.Global;
using GntCore.People.UserControles;

namespace GntCore.People
{
    /// <summary>
    /// Interaction logic for winAddUpdatePerson.xaml
    /// </summary>
    public partial class winAddUpdatePerson : Window
    {
        string _ProphilFileName = string.Empty;
        List<string> _Cities = new List<string>();
        List<string> _Wiliyas = new List<string>();
        clsPerosn _Person;
        public int PersonID { get; private set; }

        public event Action<int> OnpersonAdded; 


        private void _AddPersonHandler()
        {
            if (_Person != null)
            {
                OnpersonAdded?.Invoke(PersonID); 
            }
        }

        public enum eMode { eAddNew = 0, eUpdate = 1 }
        public eMode Mode { get; set; }

        bool _IsImageChandeg = false;
        public winAddUpdatePerson()
        {
            InitializeComponent();
            _LoadDefaultData();
            Mode = eMode.eAddNew;
            _Person = new clsPerosn();
            this.DataContext = _Person.PeopleDTO;
        }

        public winAddUpdatePerson(int PersonID)
        {
            InitializeComponent();
            _LoadDefaultData();
            this.PersonID = PersonID;
            Mode = eMode.eUpdate;

            _Person = clsPerosn.Find(PersonID);
            this.DataContext = _Person.PeopleDTO;

        }


        void _HandleGender()
        {
            _Person.PeopleDTO.Gender = Convert.ToBoolean(cmbGender.SelectedIndex);
        }

        bool _HandlePersonImage()
        {
            if (ProfileImage.Source == null)
            {
                if (MessageBox.Show("This Person will add without Picture.Are you sure you want to continue?", "Image not loaded",
                    MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
                {
                    _ProphilFileName = string.Empty;
                    return true;
                }
                else { return false; }

            }

            if (_Person.PeopleDTO.PicPath == string.Empty || _Person.PeopleDTO.PicPath == null)
            {
                //Create new Image 
                if (!clsGlobal.CreateLocalImage(ref _ProphilFileName))
                {
                    MessageBox.Show("Faild to create a copy!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return false;
                }
            }
            else
            {
                if (File.Exists(_Person.PeopleDTO.PicPath))
                {
                    if (_IsImageChandeg)
                    {
                        try
                        {
                            File.Delete(_Person.PeopleDTO.PicPath);
                        }
                        catch
                        {

                            MessageBox.Show("Cannot delete the image", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                            return false;
                        }

                        if (!clsGlobal.CreateLocalImage(ref _ProphilFileName))
                        {
                            MessageBox.Show("Faild to create a copy!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                            return false;
                        }
                    }
                }
                else
                {
                    if (!clsGlobal.CreateLocalImage(ref _ProphilFileName))
                    {
                        MessageBox.Show("Faild to create a copy!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        return false;
                    }
                }

            }
            _IsImageChandeg = false;
            ProfileImage.Source = CreateImage(_ProphilFileName);
            return true;

        }

        bool _CityHandler()
        {
            return (_Person.PeopleDTO.CityID = clsCity.GetCityIDBy(cmbCities.SelectedValue.ToString().Trim())) != -1;
        }

        void _LoadDefaultData()
        {
            _Wiliyas = clsCity.GetAllWilayas();
            cmbWilayas.ItemsSource = _Wiliyas;
            cmbWilayas.SelectedItem = "19- Sétif";
            _Cities = clsCity.GetAllCitiesByWilayaCode(19);
            cmbCities.ItemsSource = _Cities;
            cmbCities.SelectedItem = "Setif";
            cmbGender.SelectedIndex = 0;

        }

        private void btnLoadImage_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new Microsoft.Win32.OpenFileDialog
            {
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp"
            };

            if (dialog.ShowDialog() == true)
            {
                // ProfileImage.Source = new BitmapImage(new Uri(dialog.FileName));

                ProfileImage.Source = CreateImage(dialog.FileName);
                _ProphilFileName = dialog.FileName;
                ProfileImage.Visibility = Visibility.Visible;
                DefaultIcon.Visibility = Visibility.Collapsed;
                _IsImageChandeg = true;


            }
        }

        private void btnClearImage_Click(object sender, RoutedEventArgs e)
        {
            ProfileImage.Source = null;
            ProfileImage.Visibility = Visibility.Collapsed;
            DefaultIcon.Visibility = Visibility.Visible;
        }

        private void ucAddPhone_AddPhone(object sender, EventArgs e)
        {
            spPhones.Children.Add(new ucAddPhone());
        }

        int SplitWilayaCode(string Wilaya)
        {
            int.TryParse(Wilaya.Substring(0, 2), out int RersultedWilayaCode);
            return RersultedWilayaCode;
        }

        private void cmbWilayas_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _Cities = clsCity.GetAllCitiesByWilayaCode(SplitWilayaCode(cmbWilayas.SelectedValue.ToString().Trim()));
            cmbCities.ItemsSource = _Cities;
        }


        List<string> GetAllPhones()
        {
            return ucPhones.GetAllPhones();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }


        private void btnSave_Click(object sender, RoutedEventArgs e)
        {


            if (!_HandlePersonImage()) return;

            if (!_CityHandler())
            {
                MessageBox.Show("Please Choose a city", "City not found", MessageBoxButton.OK, MessageBoxImage.Error);
            }

            _HandleGender();

            _Person.PeopleDTO.PicPath = _ProphilFileName;

            _Person.PeopleDTO.PhoneList = GetAllPhones();

            if (_Person.Save())
            {
                MessageBox.Show("Person Saved :-)", "Done", MessageBoxButton.OK, MessageBoxImage.Information);
                this.Mode = eMode.eUpdate;
                lblAddNewPerson.Content = "Update Person Informations";
                lblPersonID.Content = _Person.PeopleDTO.PersonID.ToString();
                _AddPersonHandler();

            }
            else
            {
                MessageBox.Show("Person cannot be saved )-:", "Error", MessageBoxButton.OK, MessageBoxImage.Information);
            }


        }



        private void StackPanel_Loaded(object sender, RoutedEventArgs e)
        {

        }

        private BitmapImage CreateImage(string Path)
        {

            if (Path == string.Empty || Path == null || Path == "null") return null;

            byte[] imageBytes = File.ReadAllBytes(Path);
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

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            if (Mode == eMode.eUpdate)
            {
                lblAddNewPerson.Content = "Update Person Information";
                lblPersonID.Content = $"{this.PersonID}";
                (string, string) WilayaAndCity = clsAlgeriaCityData.GetWilayaAndCityNamesByCityID(_Person.PeopleDTO.CityID ?? 1);

                cmbWilayas.SelectedValue = WilayaAndCity.Item1;
                cmbCities.SelectedValue = WilayaAndCity.Item2;

                if (_Person.PeopleDTO.PicPath != string.Empty || _Person.PeopleDTO.PicPath != null)
                {
                    ProfileImage.Source = CreateImage(_Person.PeopleDTO.PicPath);
                }

                cmbGender.SelectedIndex = (_Person.PeopleDTO.Gender ?? true) ? 0 : 1;

                if (_Person.PeopleDTO.PhoneList.Count > 1)
                {
                    _Person.PeopleDTO.PhoneList.ForEach(p =>
                    {
                        if (p == _Person.PeopleDTO.PhoneList[0])
                        {
                            ucPhones.txbPrimaryPhone.Text = _Person.PeopleDTO.PhoneList[0];
                        }
                        else
                        {
                            ucPhones.spSupPhones.Children.Add(new ucSupPhone(p));
                        }
                    });
                }
                else
                    ucPhones.txbPrimaryPhone.Text = (_Person.PeopleDTO.PhoneList != null && _Person.PeopleDTO.PhoneList.Count != 0) ? _Person.PeopleDTO.PhoneList[0] : "";


                //Load WilayaCity 
                (cmbWilayas.SelectedValue, cmbCities.SelectedValue) = clsCity.GetWilayaAndCityNamesByCityID(_Person.PeopleDTO.CityID ?? 1);

            }
            else
            {
                _LoadDefaultData();
                lblAddNewPerson.Content = "Add New Person";
            }
        }

        private void ProfileImage_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {

        }
    }
}
