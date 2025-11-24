using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.IO;

namespace Pract11
{
    public class AppointmentStory : INotifyPropertyChanged
    {
        private string _date = "";
        private string _doctorId;
        private string _diagnosis = "";
        private string _recomendations = "";

        public AppointmentStory(string _date, string _doctorId, string _diagnosis, string _recomendations)
        {
            Date = _date;
            DoctorId = _doctorId;
            Diagnosis = _diagnosis;
            Recomendations = _recomendations;
        }

        public string Date { get => _date; set { if (_date != value) { _date = value; OnPropertyChanged(); } } }
        public string DoctorId { get => _doctorId; set { if (_doctorId != value) { _doctorId = value; OnPropertyChanged(); } } }
        public string Diagnosis { get => _diagnosis; set { if (_diagnosis != value) { _diagnosis = value; OnPropertyChanged(); } } }
        public string Recomendations { get => _recomendations; set { if (_recomendations != value) { _recomendations = value; OnPropertyChanged(); } } }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }
        public AppointmentStory()
        {

        }
    }
}
