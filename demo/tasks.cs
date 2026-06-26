using System;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;

namespace CyberSecurityChatBot
{//start of namespace
    public class tasks
    {//start of the class

        //global connection string , with variable declaration
        string connection = @"Data source=(localdb)\MSSQLLocalDB;Database=master";



        // AUTO CREATE TABLE METHOD
        public void CreateTableIfNotExists()
        {
            using (SqlConnection connect = new SqlConnection(connection))
            {
                try
                {
                    connect.Open();

                    // Check if table exists and create if not
                    string createTableQuery = @"
                        IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='demo_tasks' AND xtype='U')
                        BEGIN
                            CREATE TABLE demo_tasks (
                                task_id INT IDENTITY(1,1) PRIMARY KEY,
                                task_name NVARCHAR(100) NOT NULL,
                                task_description NVARCHAR(255),
                                task_dueDate NVARCHAR(50),
                                task_status NVARCHAR(20)
                            )
                        END";

                    SqlCommand createCommand = new SqlCommand(createTableQuery, connect);
                    createCommand.ExecuteNonQuery();

                    connect.Close();
                }
                catch (Exception error)
                {
                    System.Diagnostics.Debug.WriteLine("Error creating table: " + error.Message);
                }
            }
        }

        //creating method to test the connection
        public void test_connection()
        {//start of test connection method

            /*
             * SqlConnection -used to make conneciton with Database
             * SqlCommand - used to run queries , all of them
             * SqlDataReader -Used to read what is collected by
             *                 the SqlCommand , and show the user data
             */


            //connect to the database
            SqlConnection connect = new SqlConnection(connection);

            //try and catch any error that it will throw
            try
            {
                //Open the connection and close the connection
                connect.Open();
                //put the database query and run it
                MessageBox.Show("connected..");
                //then close it after you are done
                connect.Close();

            }
            catch (Exception error)
            {
                //show message error
                MessageBox.Show(error.Message);
            }

        }//end of conneciton method






        //method to insert or store the tasks 
        public void insert_task(string name,
                         string description,
                         string dueDate,
                         string status)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connection))
                {
                    conn.Open();

                    string sql =
                    @"INSERT INTO demo_tasks
            (task_name,task_description,task_dueDate,task_status)

            VALUES
            (@name,@description,@date,@status)";

                    SqlCommand cmd = new SqlCommand(sql, conn);

                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@description", description);
                    cmd.Parameters.AddWithValue("@date", dueDate);
                    cmd.Parameters.AddWithValue("@status", status);

                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        //method to auto load all the user's tasks
        public void load_tasks(ListView view_task)
        {
            view_task.Items.Clear();

            try
            {
                using (SqlConnection conn =
                    new SqlConnection(connection))
                {
                    conn.Open();

                    string sql = "SELECT * FROM demo_tasks";

                    SqlCommand cmd = new SqlCommand(sql, conn);

                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        string task =

                        $"{reader["task_id"]} | " +
                        $"{reader["task_name"]} | " +
                        $"{reader["task_description"]} | " +
                        $"Reminder: {reader["task_dueDate"]} | " +
                        $"Status: {reader["task_status"]}";

                        view_task.Items.Add(task);
                    }

                    if (view_task.Items.Count == 0)
                    {
                        view_task.Items.Add("No Tasks Found");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        //method to update tasks
        public void update_taskStatus(int id)
        {
            try
            {
                using (SqlConnection conn =
                    new SqlConnection(connection))
                {
                    conn.Open();

                    string sql =

                    @"UPDATE demo_tasks

            SET task_status='Completed'

            WHERE task_id=@id";

                    SqlCommand cmd =
                        new SqlCommand(sql, conn);

                    cmd.Parameters.AddWithValue("@id", id);

                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        //method to delete tasks
        public void delete_task(int id)
        {
            try
            {
                using (SqlConnection conn =
                    new SqlConnection(connection))
                {
                    conn.Open();

                    string sql =

                    @"DELETE FROM demo_tasks

            WHERE task_id=@id";

                    SqlCommand cmd =
                        new SqlCommand(sql, conn);

                    cmd.Parameters.AddWithValue("@id", id);

                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


    }//end of class
}//end of namespace