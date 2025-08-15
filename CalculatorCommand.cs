using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalculatorApp
{
    internal class CalculatorCommand : ICommand
    {
        private readonly Action<object> _execute;

        public CalculatorCommand(Action<object> execute)
        {
            _execute = execute;
        }

        public void Execute(object param) 
        {
            _execute(param);
        }
    }
}
