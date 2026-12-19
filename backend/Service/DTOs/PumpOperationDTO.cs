using System;
using System.Collections.Generic;
using System.Text;

namespace Service.DTOs
{
    public class PumpOperationDto
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public int OperatorId { get; set; }
        public string OperatorFirstName { get; set; } = null!;
        public string OperatorLastName { get; set; } = null!;
        public int CompanyId { get; set; }
        public string CompanyName { get; set; } = null!;
        public int AddressId { get; set; }
        public string AddressName { get; set; } = null!;
        public decimal ConcreteVolume { get; set; }
        public int AdditionalStanding { get; set; }
        public bool IsIdle { get; set; }
        public bool IsDaily { get; set; }
        public int DismantleAssemble { get; set; }
        public string PlateNumber { get; set; } = null!;
        public string PumpType { get; set; } = null!;
        public string? DistanceRange { get; set; }
        public string? Note { get; set; }
        /// <summary>Price from the stationary / non-stationary rates. Only sent to Admin and Accountant.</summary>
        public decimal? Price { get; set; }
        public string ReviewStatus { get; set; } = null!;
        public DateTime? ReviewedAt { get; set; }
        public string? ReviewedByCheckerGmail { get; set; }
    }
    
    public class CreatePumpOperationDto
    {
        public DateTime Date { get; set; }
        public int CompanyId { get; set; }
        public int AddressId { get; set; }
        public decimal ConcreteVolume { get; set; }
        public int AdditionalStanding { get; set; }
        public bool IsIdle { get; set; }
        public bool IsDaily { get; set; }
        public int DismantleAssemble { get; set; }
        public string PlateNumber { get; set; } = null!;
        public string? Note { get; set; }
    }

    public class PumpOperationUpdateResult
    {
        public PumpOperationDto Operation { get; set; } = null!;
        /// <summary>Requests created for checkers that were not on the operation before (e.g. plate changed).</summary>
        public List<PumpOperationReviewRequestLinkDto> AddedReviewRequests { get; set; } = new();
        /// <summary>Requests of checkers that were already on the operation and still are.</summary>
        public List<PumpOperationReviewRequestLinkDto> KeptReviewRequests { get; set; } = new();
    }

    public class PumpOperationDeleteResult
    {
        /// <summary>The operation as it was just before deletion.</summary>
        public PumpOperationDto Operation { get; set; } = null!;
        /// <summary>Review requests the operation had; they are gone from the database now.</summary>
        public List<PumpOperationReviewRequestLinkDto> ReviewRequests { get; set; } = new();
    }
}
