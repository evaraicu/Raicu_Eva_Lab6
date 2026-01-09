using Microsoft.ML.Data;
namespace Raicu_Eva_Lab6
{
    public class MovieRatingData
    {
        [ColumnName("userId")]
        [LoadColumn(0)]
        public float UserId { get; set; }
        [ColumnName("movieId")]
        [LoadColumn(1)]
        public float MovieId { get; set; }
        [LoadColumn(2)]
        public float Label { get; set; }
    }
}
