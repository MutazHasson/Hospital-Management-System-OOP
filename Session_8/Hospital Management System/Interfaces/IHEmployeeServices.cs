using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session_8.Hospital_Management_System.Interfaces
{
    public interface IHEmployeeServices
    {
        // Declare method signature for calculating fixed shift hours
        //FixedShiftHours 
        public int FixedShiftHours();

        // Declare property signature for fixed amount shift
        // FixedAmountShift 
        public decimal FixedAmountShift();
    }
}


// This interface defince a contract for nurse services in hospital management system