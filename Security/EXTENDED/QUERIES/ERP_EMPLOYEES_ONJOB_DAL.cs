using System.Data.SqlClient;
using System.Collections.Generic;
using Securities.Entities.Queries;

namespace Securities.DataAccessLogic.Queries
{	public partial class ERP_EMPLOYEES_ONJOB_DAL
	{
    public static List<ERP_EMPLOYEES_ONJOB> GetOnJob_ERP_EmployeesListing()
    {
        using (SqlCommand cmd = DAL_MGR.CommonSession.CreateCommand())
        {
            cmd.CommandText = @"SELECT   emp_name, employee_number, email_address, department, dept_id,
                                         POSITION, phone_number, effective_start_date, effective_end_date,
                                         null AS employee_photo
                                    FROM mbsdev.dbo.xxc_erp_employee_info
                                ORDER BY 1";
            return ERP_EMPLOYEES_ONJOB_DAL.Extract_Reader(cmd);           
        }
    }

    public static ERP_EMPLOYEES_ONJOB GetOnJob_ERP_Employee(string EmpNo)
    {
        using (SqlCommand cmd = DAL_MGR.CommonSession.CreateCommand())
        {
            cmd.CommandText = @"SELECT   emp_name, employee_number, email_address, department, dept_id,
                                         POSITION, phone_number, effective_start_date, effective_end_date,
                                         null AS employee_photo
                                    FROM mbsdev.dbo.xxc_erp_employee_info
                                where employee_number = '" + EmpNo + @"'";
            List<ERP_EMPLOYEES_ONJOB> results = ERP_EMPLOYEES_ONJOB_DAL.Extract_Reader(cmd);
            if (results.Count > 0)
                return results[0] as ERP_EMPLOYEES_ONJOB;
            else
                return null;
        }
    }
    public static ERP_EMPLOYEES_ONJOB Get_ERP_Employee(string EmpNo)
    {
        using (SqlCommand cmd = DAL_MGR.CommonSession.CreateCommand())
        {
            cmd.CommandText = @"SELECT   emp_name, employee_number, email_address, department, dept_id,
                                         POSITION, phone_number, effective_start_date, effective_end_date,
                                         null AS employee_photo
                                    FROM mbsdev.dbo.xxc_erp_employee_info
                                where employee_number = '" + EmpNo + @"'";
            List<ERP_EMPLOYEES_ONJOB> results = ERP_EMPLOYEES_ONJOB_DAL.Extract_Reader(cmd);
            if (results.Count > 0)
                return results[0] as ERP_EMPLOYEES_ONJOB;
            else
                return null;
        }
    }

    public static System.Drawing.Image GetEmployeePhoto(string empNo)
    {       
        SqlCommand cmd = new SqlCommand(@"
                                SELECT pi.image
                                  FROM hr.per_all_people_f papf, hr.per_images pi
                                 WHERE papf.employee_number LIKE '"+empNo+@"' 
                                   AND papf.person_id = pi.parent_id(+)
                                   AND ROWNUM = 1");
        //cmd.InitialLONGFetchSize = (int)cmd.FetchSize;
        object result = MISC_DAL.GetByExecuteScaler(cmd);
        if (result != null && result != System.DBNull.Value)
        {
            byte[] data = (byte[])result;
            System.IO.MemoryStream stream = new System.IO.MemoryStream();
            stream.Write(data, 0, data.Length);
            stream.Position = 0;
            System.Drawing.Image img = System.Drawing.Image.FromStream(stream);
            stream.Close();
            return img;
        }
        else
            return null;
    }
	}
}
	
