using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.DirectoryServices.ActiveDirectory;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vezérlőpult.ViewModels
{
    public class ElevatorViewModel : ViewModelBase
    {
        private int _currentFloor = 0;
        private string _message = "";
        private DoorState _door;
        private int _passengerCount;

        public int CurrentFloor
        {
            get { return _currentFloor; }
            set { _currentFloor = value; OnPropertyChanged(nameof(CurrentFloor)); OnPropertyChanged(nameof(FloorName)); }
        }

        public string Message
        {
            get { return _message; }
            set { _message = value; OnPropertyChanged(nameof(Message)); }

          
        }

        public string FloorName
        {
            get
            {
                if(CurrentFloor == 0)
                {
                    return "Ground floor";
                }
                else if(CurrentFloor == 5)
                {
                    return "Top floor";
                }
                else
                {
                    return "Floor" + _currentFloor;
                }
            }
        }


        public DoorState Door
        {
            get { return _door; }
            set { _door = value; OnPropertyChanged(nameof(Door)); }
        }

        public int PassangerCount
        {
            get { return _passengerCount; }
            set { _passengerCount = value; OnPropertyChanged(nameof(PassangerCount)); OnPropertyChanged(nameof(TotalWeight)); OnPropertyChanged(nameof(WeightColor)); }
        }

        public int TotalWeight
        {
            get
            {
                return _passengerCount * 75;
            }
        }

        public bool IsOverLoaded
        {
            get
            {
               return TotalWeight > 400;
            }
        }

        public string WeightColor { get { return IsOverLoaded ? "Red" : "Black"; } }




        public RelayCommand UpCommand { get; }
        public RelayCommand DownCommand { get; }
        public RelayCommand OpenCommand { get; }
        public RelayCommand CloseCommand { get; }
        public RelayCommand InCommand { get; }
        public RelayCommand OutCommand { get; }


        public ElevatorViewModel()
        {
            Door = DoorState.Closed;
            UpCommand = new RelayCommand(MoveUp);
            DownCommand = new RelayCommand(()=>MoveDown())  ;
            OpenCommand = new RelayCommand(OpenDoor);
            CloseCommand = new RelayCommand(CloseDoor);
            InCommand = new RelayCommand(PassengerIn);
            OutCommand = new RelayCommand(PassengerOut);

        }


        public void MoveUp()
        {
            if (!IsReadyToMove())
            {
                return;
            }
            if(CurrentFloor < 5)
            {
                CurrentFloor++;
                Message = string.Empty;

            }
            else if (IsOverLoaded)
            {
                Message = "The elevator is overloaded";
                return false;
            }
            else
            {

                Message = "This is the top floor!";
            }
            
        }

        public void MoveDown()
        {
            if (!IsReadyToMove())
            {
                return;
            }
            if (CurrentFloor > 0)
            {
                CurrentFloor--;
                Message = string.Empty;

            }
            else
            {
                Message = "This is the ground floor!";

            }
        }

        public void OpenDoor()
        {
            Door = DoorState.Open;
            Message = string.Empty;
        }

        public void CloseDoor()
        {
            Door = DoorState.Closed;
            Message = string.Empty;
        }

        private bool IsReadyToMove()
        {
            if(Door == DoorState.Open)
            {
                Message = "Close the door first!";
                    return false;
            }
            else
            {
                return true;
            }
        }

        public void PassengerIn()
        {
            if(Door == DoorState.Open)
            {
                Message = "Open the door first";
            }
            else if(IsOverLoaded)
            {
                Message = "The elevator is overloaded";
            }
            else
            {
                PassangerCount++;
                Message = string.Empty;
            }
        }

        public void PassengerOut()
        {
            if (Door == DoorState.Open)
            {
                Message = "Open the door first";
            }
            else if (PassangerCount == 0)
            {
                Message = "The elevator is empty";
            }
            else
            {
                PassangerCount--;
                Message = string.Empty;
            }
        }
    }
}
