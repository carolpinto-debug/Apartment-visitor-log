using System;

namespace Apartmentvisitorlog
{
    public class DeliveryDetails
    {
        // From Form1
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }

        // From Form2
        public string ApartmentName { get; set; }
        public string UnitNumber { get; set; }
        public string Purpose { get; set; }

        // From Form3 / Form4
        public string CompanyName { get; set; }           // Used by both Delivery and Maintenance
        public string DeliveryType { get; set; }
        public string MaintenanceType { get; set; }
        public string VehicleDetails { get; set; }

        // From Form5
        public string ActionType { get; set; }            // "Check In" or "Check Out"

        // From Form6
        private DateTime _actionTimestamp;
        public DateTime ActionTimestamp
        {
            get => _actionTimestamp;
            set => _actionTimestamp = value == default ? DateTime.Now : value;
        }

        // Auto-formatted date and time from ActionTimestamp
        public string ActionDate => ActionTimestamp.ToString("dd-MM-yyyy");
        public string ActionTime => ActionTimestamp.ToString("HH:mm:ss");

        // Constructor
        public DeliveryDetails()
        {
            _actionTimestamp = DateTime.Now;
        }

        // Debug/logging
        public override string ToString()
        {
            return $"Name: {Name}, Phone: {Phone}, Email: {Email}, " +
                   $"Apartment: {ApartmentName}, Unit: {UnitNumber}, Purpose: {Purpose}, " +
                   $"Company: {CompanyName}, DeliveryType: {DeliveryType}, MaintenanceType: {MaintenanceType}, Vehicle: {VehicleDetails}, " +
                   $"Action: {ActionType}, Date: {ActionDate}, Time: {ActionTime}";
        }
    }
}
