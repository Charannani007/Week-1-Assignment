using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using ZelisTrainingLibrary.Models;

namespace ZelisTrainingLibrary.Repos
{
    public class ADOTraining : ITraining
    {
        SqlConnection con;
        SqlCommand cmd;

        public ADOTraining()
        {
            con = new SqlConnection();
            con.ConnectionString = @"data source = (localdb)\MSSQLLocalDB; database = ZelisTrainingDB; integrated security = true";
            cmd = new SqlCommand();
            cmd.Connection = con;
        }

        public void DeleteTraining(int id)
        {
            cmd.CommandText = $"delete from Training where TrainingId = {id}";
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

        }

        public List<Technology> GetAllTechnologiesByTrainer(int id)
        {
            cmd.CommandText = $"SELECT T.TechnologyId, T.TechName, T.TechLevel, T.Duration FROM Technology T INNER JOIN Training TR ON T.TechnologyId = TR.TechnologyId WHERE TR.TrainerId = {id}";
            con.Open();
            List<Technology> technologies = new List<Technology>();
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                Technology item = new Technology();
                item.TechnologyId = (int)(reader["TechnologyId"]);
                item.TechName = (string)(reader["TechName"]);
                item.TechLevel = (string)(reader["TechLevel"]);
                item.Duration = (int)(reader["Duration"]);
                technologies.Add(item);

            }
            con.Close();
            return technologies;

        }

        public List<Training> GetAllTrainingsByTrainer(int id)
        {
            cmd.CommandText = $"select * from Training where TrainerId = {id}";
            con.Open();
            List<Training> training = new List<Training>();
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                Training item = new Training();
                item.TrainingId = (int)(reader["TrainingId"]);
                item.TrainerId = (int)(reader["TrainerId"]);
                item.TechnologyId = (int)(reader["TechnologyId"]);
                item.StartDate = DateOnly.FromDateTime((DateTime)reader["StartDate"]);
                item.EndDate = DateOnly.FromDateTime((DateTime)reader["EndDate"]);
                training.Add(item);
            }
            con.Close();
            return training;
        }

        public List<Training> GetAllTrainings()
        {
            cmd.CommandText = $"select * from Training";
            con.Open();
            List<Training> training = new List<Training>();
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                Training item = new Training();
                item.TrainingId = (int)(reader["TrainingId"]);
                item.TrainerId = (int)(reader["TrainerId"]);
                item.TechnologyId = (int)(reader["TechnologyId"]);
                item.StartDate = DateOnly.FromDateTime((DateTime)reader["StartDate"]);
                item.EndDate = DateOnly.FromDateTime((DateTime)reader["EndDate"]);
                training.Add(item);
            }
            con.Close();
            return training;
        }

        public Training GetTraining(int id)
        {
            cmd.CommandText = $"select * from Training where TrainingId = {id}";
            con.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            if (reader.HasRows)
            {
                reader.Read();
                Training item = new Training();
                item.TrainingId = (int)(reader["TrainingId"]);
                item.TrainerId = (int)(reader["TrainerId"]);
                item.TechnologyId = (int)(reader["TechnologyId"]);
                item.StartDate = DateOnly.FromDateTime((DateTime)reader["StartDate"]);
                item.EndDate = DateOnly.FromDateTime((DateTime)reader["EndDate"]);
                con.Close();
                return item;
            }
            else
            {
                con.Close();
                throw new TrainingException("Training Not Found ");
            }

        }

        public void NewTraining(Training training)
        {
            cmd.CommandText = $"INSERT INTO Training VALUES({training.TrainingId}, {training.TrainerId}, {training.TechnologyId}, '{training.StartDate:yyyy-MM-dd}', '{training.EndDate:yyyy-MM-dd}')";
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
        }

        public void UpdateTraining(int id, Training training)
        {
            cmd.CommandText = $"update Training set TrainerId = {training.TrainerId}, TechnologyId = {training.TechnologyId}, StartDate = '{training.StartDate:yyyy-MM-dd}', EndDate = '{training.EndDate:yyyy-MM-dd}' where TrainingId = {training.TrainingId}";
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

        }
    }
}
