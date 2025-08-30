using MatrixApp.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;

namespace MatrixApp.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Generate(int size, string operation)
        {
            var model = new MatrixViewModel { Size = size, Operation = operation };

            for (int i = 0; i < size; i++)
            {
                model.MatrixA.Add(new List<int>());
                model.MatrixB.Add(new List<int>());
                for (int j = 0; j < size; j++)
                {
                    model.MatrixA[i].Add(0);
                    model.MatrixB[i].Add(0);
                }
            }

            return View("Input", model);
        }

        [HttpPost]
        public ActionResult Calculate(MatrixViewModel model)
        {
            int n = model.Size;
            model.Result = new List<List<int>>();

            for (int i = 0; i < n; i++)
            {
                model.Result.Add(new List<int>());
                for (int j = 0; j < n; j++)
                {
                    int value = 0;
                    if (model.Operation == "Add")
                    {
                        value = model.MatrixA[i][j] + model.MatrixB[i][j];
                    }
                    else if (model.Operation == "Multiply")
                    {
                        for (int k = 0; k < n; k++)
                            value += model.MatrixA[i][k] * model.MatrixB[k][j];
                    }
                    model.Result[i].Add(value);
                }
            }

            return View("Result", model);
        }
    }
}
