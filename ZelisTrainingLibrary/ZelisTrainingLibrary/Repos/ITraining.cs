using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZelisTrainingLibrary.Models;

namespace ZelisTrainingLibrary.Repos
{
    public interface ITraining
    {
        void NewTraining(Training training);
        void UpdateTraining(int id, Training training);
        void DeleteTraining(int id);
        Training GetTraining(int id);
        List<Training> GetAllTrainings();
        List<Training> GetAllTrainingsByTrainer(int id);
        List<Technology> GetAllTechnologiesByTrainer(int id);
    }
}
