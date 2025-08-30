using System.Collections.Generic;

namespace MatrixApp.Models
{
    public class MatrixViewModel
    {
        public int Size { get; set; }
        public List<List<int>> MatrixA { get; set; }
        public List<List<int>> MatrixB { get; set; }
        public List<List<int>> Result { get; set; }
        public string Operation { get; set; }   

        public MatrixViewModel()
        {
            MatrixA = new List<List<int>>();
            MatrixB = new List<List<int>>();
            Result = new List<List<int>>();
        }
    }
}
