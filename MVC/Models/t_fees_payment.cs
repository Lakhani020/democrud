namespace MVC;

public class t_fees_payment
{
    public int PaymentId{get;set;}

    public int StudentId{get;set;}

    public int CourseId{get;set;}

    public string Course_Name{get;set;}

    public int Semester{get;set;}

    public int TotalFees{get;set;}

    public int Discount{get;set;}

    public int FinalFees{get;set;}

    public string PaymentDate{get;set;}

    public string Status{get;set;}
}
