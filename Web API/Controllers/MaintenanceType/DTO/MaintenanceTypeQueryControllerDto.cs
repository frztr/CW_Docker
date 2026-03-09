
    using Microsoft.AspNetCore.Mvc;
    public class MaintenanceTypeQueryControllerDto
    {
        public int Count { get; set; } = 50;

        public int Offset { get; set; } = 0;
        
        public String SortBy { get; set; } = "";
        
        public String SortDirection { get; set; } = "";
    }