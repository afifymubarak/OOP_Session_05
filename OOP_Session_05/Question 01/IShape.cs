using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Session_05.Question_01
{
    internal interface IShape
    {
        #region Properties
        double Area { get; }
        #endregion

        #region Method
        void DisplayShapeInfo();
        #endregion


    }
}
