using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.OleDb;
using System.Collections;
using System.Windows.Forms;

namespace TWPFitnessTracker
{
    public class DatabaseClass
    {
        OleDbCommand mycmd;  //to create SQL statements
        OleDbDataReader myreader;  //to read data from database
        OleDbConnection conn; //to create connection object
        String constr;   //to define connection string

        public DatabaseClass() // constructor function
        {

            constr = "Provider=Microsoft.ACE.OLEDB.12.0;" +
                                      "Data Source=" + Application.StartupPath + @"\TWPDB.mdb";
            conn = new OleDbConnection();
            conn.ConnectionString = constr;

        }

        public void CreateUser(string uName, string password, float tarCal)
        {

            string query = "INSERT INTO [tblUser]([name], [password], [targetCal]) VALUES('"
          + uName + "','" + password + "'," + tarCal + ")";
            conn.Open();
            mycmd = new OleDbCommand(query, conn);

            mycmd.ExecuteScalar();
            conn.Close();
        }
        public int checkExistingUser(string uname) //type (Data type) function 
        {
            mycmd = new OleDbCommand();
            mycmd.Connection = conn;

            OleDbDataReader reader;
            int id = 0;
            string query = "Select uid  from [tblUser] where name='" + uname + "'";
            mycmd.CommandText = query;
            conn.Open();
            reader = mycmd.ExecuteReader();
            try
            {

                if (reader.Read())
                    id = int.Parse(reader.GetValue(0).ToString());
                else id = 0;

                reader.Close();
                return id;
            }
            catch (OleDbException oex) { throw oex; }
            finally
            {
                conn.Close();
            }
        }
        public int Login(string uname, string password) //type (Data type) function 
        {
            mycmd = new OleDbCommand();
            mycmd.Connection = conn;
            OleDbDataReader reader;
            int id = 0;
            string query = "Select uid  from [tblUser] where name='" + uname + "' AND password='" + password + "'";
            mycmd.CommandText = query;
            conn.Open();
            reader = mycmd.ExecuteReader();
            try
            {

                if (reader.Read())
                {
                    string str = reader.GetValue(0).ToString();
                    if (str == "")
                    {
                        id = 0;
                    }
                    else id = int.Parse(str);
                }
                else id = 0;

                reader.Close();
                return id;
            }


            catch (OleDbException oex) { throw oex; }
            finally
            {
                conn.Close();
            }
        }
        public void insertCalvalue(int uid, int aid, float m1, float m2, float m3, float curcal)
        {


            string query = "INSERT INTO [tblMetric]([uid],[aid],[m1],[m2],[m3],[Cal]) VALUES (" + uid + "," + aid + "," + m1 + "," + m2 + "," + m3 + "," + curcal + ")";

            conn.Open();
            mycmd = new OleDbCommand(query, conn);

            mycmd.ExecuteScalar();
            conn.Close();
        }
        public float getTotalCal(int uid)
        {
            mycmd = new OleDbCommand();
            mycmd.Connection = conn;
            OleDbDataReader reader;
            float totalCal = 0.0f;
            string query = "Select Sum(cal) from [tblMetric] where uid=" + uid;
            mycmd.CommandText = query;
            conn.Open();
            reader = mycmd.ExecuteReader();
            try
            {
                if (reader.Read())
                {
                    string str = reader.GetValue(0).ToString();
                    if (str == "") return 0f;
                    else
                    {
                        totalCal = float.Parse(str);
                    }
                }

                reader.Close();
                return totalCal;
            }

            catch (OleDbException oex) { throw oex; }
            finally
            {
                conn.Close();
            }
        }
        public float getGoalCal(int uid)
        {
            mycmd = new OleDbCommand();
            mycmd.Connection = conn;
            OleDbDataReader reader;
            float totalCal = 0.0f;
            string query = "Select targetCal from [tblUser] where uid=" + uid;
            mycmd.CommandText = query;
            conn.Open();
            reader = mycmd.ExecuteReader();
            try
            {
                if (reader.Read())
                {
                    string str = reader.GetValue(0).ToString();
                    if (str == "") return 0f;
                    else
                    {
                        totalCal = float.Parse(str);
                    }
                }

                reader.Close();
                return totalCal;
            }

            catch (OleDbException oex) { throw oex; }
            finally
            {
                conn.Close();
            }
        }

    }
}
