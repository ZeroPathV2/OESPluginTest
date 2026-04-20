using IntelliCAD.ApplicationServices;
using IntelliCAD.EditorInput;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Teigha.DatabaseServices;
using Teigha.Runtime;

namespace OESPlugin
{
    public class DrawLineClass
    {
        [CommandMethod("TESTDRAWLINE")]
        public void DrawLineTest()
        {
            var ed = Application.DocumentManager.MdiActiveDocument.Editor;
            ed.WriteMessage("\nDraw Line Works!");
        }

        [CommandMethod("DRAWLINE")]
        public void DrawLine()
        {
            var doc = Application.DocumentManager.MdiActiveDocument;
            var db = doc.Database;
            var ed = doc.Editor;

            var p1 = ed.GetPoint("\nPick starting point:");
            if (p1.Status != PromptStatus.OK) return;

            var p2 = ed.GetPoint("\nPick end point:");
            if (p2.Status != PromptStatus.OK) return;

            using (var tr = db.TransactionManager.StartTransaction()) 
            {
                var bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
                var btr = (BlockTableRecord)tr.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite);

                var line = new Line(p1.Value, p2.Value);

                btr.AppendEntity(line);
                tr.AddNewlyCreatedDBObject(line, true);

                tr.Commit();
            }

        }


    }
}
