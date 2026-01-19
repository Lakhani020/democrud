using Npgsql;

namespace MVC;

public class UserHelper
{
    private readonly string _connectionString = "Server=cipg01;port=6432;Database=Dhruv_intern123;Username=postgres;Password=123456";


    public bool AddCourse(t_Course course)
    {
        using var conn=new NpgsqlConnection(_connectionString);

        conn.Open();

        string qry="INSERT INTO t_course_fees(Course_Name,Semester,BaseFees,LabFees,ExamFees)VALUES(@cnm,@sem,@bf,@lf,@ef)";

        using var cmd=new NpgsqlCommand(qry,conn);

        cmd.Parameters.AddWithValue("@cnm",course.Course_Name);
        cmd.Parameters.AddWithValue("@sem",course.Semester);
        cmd.Parameters.AddWithValue("@bf",course.BaseFees);
        cmd.Parameters.AddWithValue("@lf",course.LabFees);
        cmd.Parameters.AddWithValue("@ef",course.ExamFees);

        return cmd.ExecuteNonQuery()>0;
    }

    public List<t_Course> allcourse()
    {
        List<t_Course>list=new List<t_Course>();

        using var conn=new NpgsqlConnection(_connectionString);

        conn.Open();

        string qry="SELECT * FROM t_course_fees";

        using var cmd=new NpgsqlCommand(qry,conn);

        using var cd=cmd.ExecuteReader();


        while (cd.Read())
        {
            list.Add(new t_Course
            {

                CourseId=Convert.ToInt32(cd["CourseId"]),
                Course_Name=cd["Course_Name"].ToString(),
                Semester=Convert.ToInt32(cd["Semester"]),
                BaseFees=Convert.ToInt32(cd["BaseFees"]),
                LabFees=Convert.ToInt32(cd["LabFees"]),
                ExamFees=Convert.ToInt32(cd["ExamFees"])
                
            });
        }
        return list;
    }


    public bool DeleteCourse(int cid)
    {
        using var conn=new NpgsqlConnection(_connectionString);

        conn.Open();

        string qry="DELETE FROM t_course_fees WHERE CourseId=@cid";

        using var cmd=new NpgsqlCommand(qry,conn);

        cmd.Parameters.AddWithValue("@cid",cid);

        return cmd.ExecuteNonQuery()>0;
    }

    public bool UpdateCourse(t_Course course)
    {
        using var conn=new NpgsqlConnection(_connectionString);

        conn.Open();

        string qry="UPDATE t_course_fees SET Course_Name=@cnm,Semester=@sem,BaseFees=@bf,LabFees=@lf,ExamFees=@ef WHERE CourseId=@cid";

        using var cmd=new NpgsqlCommand(qry,conn);

        cmd.Parameters.AddWithValue("@cnm",course.Course_Name);
        cmd.Parameters.AddWithValue("@sem",course.Semester);
        cmd.Parameters.AddWithValue("@bf",course.BaseFees);
        cmd.Parameters.AddWithValue("@lf",course.LabFees);
        cmd.Parameters.AddWithValue("@ef",course.ExamFees);
        cmd.Parameters.AddWithValue("@cid",course.CourseId);

        return cmd.ExecuteNonQuery()>0;
    }

    public List<t_Course> Courses(int sem)
    {
        List<t_Course> list=new List<t_Course>();

        using var conn=new NpgsqlConnection(_connectionString);

        conn.Open();

        string qry="SELECT * FROM t_course_fees WHERE Semester=@sem";

        using var cmd=new NpgsqlCommand(qry,conn);

        cmd.Parameters.AddWithValue("@sem",sem);

        using var cd=cmd.ExecuteReader();

        while (cd.Read())
        {
            list.Add(new t_Course
            {

                CourseId=Convert.ToInt32(cd["CourseId"]),
                Course_Name=cd["Course_Name"].ToString(),
                Semester=Convert.ToInt32(cd["Semester"]),
                BaseFees=Convert.ToInt32(cd["BaseFees"]),
                LabFees=Convert.ToInt32(cd["LabFees"]),
                ExamFees=Convert.ToInt32(cd["ExamFees"])
                
            });
        }

        return list;
    }


    public bool Addpay(t_fees_payment fees_Payment)
    {
        using var conn=new NpgsqlConnection(_connectionString);

        conn.Open();

        string qry="INSERT INTO t_fees_payment(StudentId,CourseId,Course_Name,Semester,TotalFees,Discount,FinalFees,PaymentDate,Status)VALUES(1,@cd,@cnm,@sem,@tf,@dis,@fp,@pd,'Paid')";

        using  var cmd=new NpgsqlCommand(qry,conn);

        cmd.Parameters.AddWithValue("@cd",fees_Payment.CourseId);
        cmd.Parameters.AddWithValue("@cnm",fees_Payment.Course_Name);
        cmd.Parameters.AddWithValue("@sem",fees_Payment.Semester);
        cmd.Parameters.AddWithValue("@tf",fees_Payment.TotalFees);
        cmd.Parameters.AddWithValue("@pd",fees_Payment.PaymentDate);
        cmd.Parameters.AddWithValue("@dis",fees_Payment.Discount);
        cmd.Parameters.AddWithValue("@fp",fees_Payment.FinalFees);

        return cmd.ExecuteNonQuery()>0;
    }

  public bool IsFeesAlreadyPaid(int studentId, int courseId, int semester)
{
    using var conn = new NpgsqlConnection(_connectionString);
    conn.Open();

    string qry = @"SELECT COUNT(*) 
                   FROM t_fees_payment 
                   WHERE StudentId=@sid 
                     AND CourseId=@cid 
                     AND Semester=@sem";

    using var cmd = new NpgsqlCommand(qry, conn);
    cmd.Parameters.AddWithValue("@sid", studentId);
    cmd.Parameters.AddWithValue("@cid", courseId);
    cmd.Parameters.AddWithValue("@sem", semester);

    int count = Convert.ToInt32(cmd.ExecuteScalar());

    return count > 0;
}

public int TotalPaidStudents(int courseId)
{
    using var conn = new NpgsqlConnection(_connectionString);
    conn.Open();

    string qry = "SELECT COUNT(*) FROM t_fees_payment WHERE CourseId=@cid";
    using var cmd = new NpgsqlCommand(qry, conn);
    cmd.Parameters.AddWithValue("@cid", courseId);

    return Convert.ToInt32(cmd.ExecuteScalar());
}

public int TotalCollection(int courseId)
{
    using var conn = new NpgsqlConnection(_connectionString);
    conn.Open();

    string qry = "SELECT SUM(TotalFees) FROM t_fees_payment WHERE CourseId=@cid";
    using var cmd = new NpgsqlCommand(qry, conn);
    cmd.Parameters.AddWithValue("@cid", courseId);

    var res = cmd.ExecuteScalar();
    return res == DBNull.Value ? 0 : Convert.ToInt32(res);
}


}
