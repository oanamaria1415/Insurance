using System.Threading.Tasks;
using Insurance.Models;

namespace Insurance.Services
{
    public interface IChargesPredictionService
    {
        Task<float> PredictAsync(ChargesPredictionViewModel input);
    }
}
