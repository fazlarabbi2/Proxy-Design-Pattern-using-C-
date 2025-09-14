using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProxyDesignPattern
{
    public class SharedFolderProxy(Employee employee)
    {
        private ISharedFolder sharedFolder;
        private Employee employee = employee;

        public void PerformRwOperations()
        {
            if (employee.Role.ToUpper() == "CEO" || employee.Role.ToUpper() == "Manager")
            {
                sharedFolder = new SharedFolder();
                Console.WriteLine("Shared Folder Proxy makes call to the RealFolder 'PerformedRWOperations method'");
                sharedFolder.PerformRWOperations();
            }
            else
            {
                Console.WriteLine("Shared Folder proxy says 'You don't have permission to access this foder'");
            }
        }
    }
}
