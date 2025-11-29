using System;
using System.Collections.Generic;
using System.Text;

namespace AutomatedTestingActivity.Services
{
    public interface IValidationService
    {
        bool IsPasswordStrong(string password);
    }

}
