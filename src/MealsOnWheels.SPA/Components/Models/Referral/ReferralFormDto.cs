namespace MealsOnWheels.SPA.Components.Models.Referral
{
    public class ReferralFormDto
    {
        public long MoWId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string AddressLine1 { get; set; } = string.Empty;
        public string AddressLine2 { get; set; } = string.Empty;
        public string Suburb { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Zipcode { get; set; } = string.Empty;
        public string EmailId { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string EmergencyContactNumber { get; set; } = string.Empty;
        public string Dhb { get; set; } = string.Empty;
        public string Kitchen { get; set; } = string.Empty;
        public string DeliveryInstructions { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public DateTime? DateOfBirth { get; set; }
        public string Ethnicity { get; set; } = string.Empty;
        public string NhiNo { get; set; } = string.Empty;
        public string ReferrerId { get; set; } = string.Empty;
        public DateTime? ReferralDate { get; set; }
        public string AccountEmail { get; set; } = string.Empty;
        public string AccountContact { get; set; } = string.Empty;
        public string AccountAddress { get; set; } = string.Empty;
        public string HearingDetails { get; set; } = string.Empty;
        public string SightDetails { get; set; } = string.Empty;
        public string MobilityDetails { get; set; } = string.Empty;
        public string AltName { get; set; } = string.Empty;
        public string AltEmail { get; set; } = string.Empty;
        public string AltContact { get; set; } = string.Empty;
        public string AltAddress { get; set; } = string.Empty;
        public DateTime? AltReferralDate { get; set; }
        public string AltRegion { get; set; } = string.Empty;
        public string AltKitchen { get; set; } = string.Empty;
        public string AltRoute { get; set; } = string.Empty;
        public string AltAdviceAboutCost { get; set; } = string.Empty;
        public string AltReferredByAco { get; set; } = string.Empty;
        public string AltClaimNumber { get; set; } = string.Empty;
        public string AltPONumber { get; set; } = string.Empty;
        public DateTime? AltStartDate { get; set; }
        public DateTime? AltEndDate { get; set; }
        public string AltGender { get; set; } = string.Empty;
        public DateTime? AltDateOfBirth { get; set; }
        public string? DaysRequired { get; set; }
        public string? FoodAllergies { get; set; }
        public string? Specify { get; set; }
        public string? HotMealTypeStandard { get; set; }
        public string? HotMealTypeVegetarian { get; set; }
        public string? DessertType { get; set; }
        public string? MealPreparation { get; set; }
        public string? ClientPreference { get; set; }
        public string? ReferredByAcc { get; set; }
        public string? ReferralStats { get; set; }
        public DateTime? DateOfFirstDelivery { get; set; }
        public DateTime? DateOfLastDelivery { get; set; }
        public string? NameOfAccountHolder { get; set; }
        public string? NameOfBank { get; set; }
        public string? BranchOfBank { get; set; }
        public string? BankAccountNumber { get; set; }
        public string? BankOfAddress { get; set; }
        public long CreatedBy { get; set; }
        public long ModifiedBy { get; set; }
        public string Status { get; set; } = "";
    }
}
