using IntelliCAD.ApplicationServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Teigha.Runtime;

namespace OESPlugin
{
    public class TestClass
    {
        [CommandMethod("TEST")]
        public void Test()
        {
            var ed = Application.DocumentManager.MdiActiveDocument.Editor;
            ed.WriteMessage("\nPlugin Connected...");
        }
    }
}
