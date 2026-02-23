namespace Domain.DTO.Payement
{
    /// <summary>
    /// Dto for the payments history input
    /// </summary>
    public  class PaymentHistoryInputDTO
    {
       public  string? firstName {  get; set; } 
       public  DateTime? startDate { get; set; }    
       public DateTime? endDate {  get; set; } 
       public int pageNumber { get; set; }  
       public int pageSize { get; set; }    
    }
}
