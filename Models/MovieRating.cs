using Microsoft.ML.Data;
namespace Raicu_Eva_Lab6
{
    public class MovieRating
    {
        [LoadColumn(0)]
        public float userId;
        [LoadColumn(1)]
        public float moviedId;
        [LoadColumn(2)]
        public float Label;
    }
}
