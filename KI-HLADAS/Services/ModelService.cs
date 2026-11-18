using System.Collections.Generic;
using KI_HLADAS.Models;
using KI_HLADAS.Repositories;

namespace KI_HLADAS.Services
{
    public class ModelService
    {
        private readonly CarModelRepository _repo;

        public ModelService(CarModelRepository repo)
        {
            _repo = repo;
        }

        public List<string> GetModelNames()
        {
            return _repo.GetModelNames();
        }

        public ModelData Load(string modelName)
        {
            return _repo.LoadFull(modelName);
        }

        public bool Exists(string modelName)
        {
            return _repo.GetModel(modelName) != null;
        }

        public void SaveFull(ModelData data)
        {
            _repo.SaveFull(data);
        }

        public void SaveAlgorithm(AlgorithmParam alg)
        {
            _repo.SaveAlgorithmParam(alg);
        }

        public void SaveJudgment(JudgmentSpec spec)
        {
            _repo.SaveJudgmentSpec(spec);
        }

        public void DeleteByName(string modelName)
        {
            _repo.DeleteByName(modelName);
        }
    }
}
