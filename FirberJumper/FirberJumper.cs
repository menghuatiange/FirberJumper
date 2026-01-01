using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace FirberJumper
{
    public enum ColorIndex { Black = 0, Red = 1, Yellow = 2, Green = 3, Cyan = 4, Blue = 5, Magenta = 6, White = 7, Transparent = 256 }
    public enum Direction { Left, Right }
    public enum DustCapType { Normal, LongTail }
    public class Drawer
    {
        public void SetColor(ObjectId objectId, ColorIndex colorIndex)
        {
            //获取当前文档和数据库
            Document acDoc = Application.DocumentManager.MdiActiveDocument;
            Database acCurDb = acDoc.Database;

            //开始一个事务
            using (Transaction acTrans = acCurDb.TransactionManager.StartTransaction())
            {
                // Open the selected object for write
                Entity acEnt = acTrans.GetObject(objectId, OpenMode.ForWrite) as Entity;

                acEnt.ColorIndex = (int)colorIndex;

                //把新对象保存到数据库
                acTrans.Commit();
            }
        }

        public ObjectId UserPolyline(Double[,] points)
        {
            ObjectId objectId;
            //获取当前文档和数据库
            Document acDoc = Application.DocumentManager.MdiActiveDocument;
            Database acCurDb = acDoc.Database;

            //开始一个事务
            using (Transaction acTrans = acCurDb.TransactionManager.StartTransaction())
            {
                //以读取的方式打开块表
                BlockTable acBlkTbl;
                acBlkTbl = acTrans.GetObject(acCurDb.BlockTableId, OpenMode.ForRead) as BlockTable;

                //以写入的方式打开块表记录模型空间
                BlockTableRecord acBlkTblRec;
                acBlkTblRec = acTrans.GetObject(acBlkTbl[BlockTableRecord.ModelSpace], OpenMode.ForWrite) as BlockTableRecord;

                //创建一个二维点进行存放传入数据
                Point2d[] acPoint2d = new Point2d[points.GetLength(0)];
                //创建一个多线段
                using (Polyline acPoly = new Polyline())
                {
                    //循环传入的二维点
                    for (int i = 0; i < points.GetLength(0); i++)
                    {
                        acPoint2d[i] = new Point2d(points[i, 0], points[i, 1]);
                        acPoly.AddVertexAt(i, acPoint2d[i], 0, 0, 0);
                    }

                    acPoly.Closed = true;
                    
                    //把新对象添加到块表记录和事务
                    acBlkTblRec.AppendEntity(acPoly);
                    acTrans.AddNewlyCreatedDBObject(acPoly, true);
                    objectId = acPoly.ObjectId;
                }

                //把新对象保存到数据库
                acTrans.Commit();
            }
            return objectId;
        }
        public void Rotation(ObjectId objectId, double angle)
        {
            //获取当前文档和数据库
            Document acDoc = Application.DocumentManager.MdiActiveDocument;
            Database acCurDb = acDoc.Database;

            //开始一个事务
            using (Transaction acTrans = acCurDb.TransactionManager.StartTransaction())
            {
                // Open the selected object for write
                Entity acEnt = acTrans.GetObject(objectId, OpenMode.ForWrite) as Entity;

                Matrix3d curUCSMatrix = acDoc.Editor.CurrentUserCoordinateSystem;
                CoordinateSystem3d curUCS = curUCSMatrix.CoordinateSystem3d;

                // Rotate the polyline 45 degrees, around the Z-axis of the current UCS
                // using a base point of (4,4.25,0)
                acEnt.TransformBy(Matrix3d.Rotation(Math.PI,
                                                     curUCS.Zaxis,
                                                     new Point3d( 0, 0, 0)));
                //把新对象保存到数据库
                acTrans.Commit();
            }
        }

        public void Move(ObjectId objectId, Point3d insertPoint)
        {
            //获取当前文档和数据库
            Document acDoc = Application.DocumentManager.MdiActiveDocument;
            Database acCurDb = acDoc.Database;

            //开始一个事务
            using (Transaction acTrans = acCurDb.TransactionManager.StartTransaction())
            {
                // Open the selected object for write
                Entity acEnt = acTrans.GetObject(objectId, OpenMode.ForWrite) as Entity;

                // Create a matrix and move the circle using a vector from (0,0,0) to insertPoint
                Point3d acPt3d = new Point3d(0, 0, 0);
                Vector3d acVec3d = acPt3d.GetVectorTo(insertPoint);

                acEnt.TransformBy(Matrix3d.Displacement(acVec3d));
                //把新对象保存到数据库
                acTrans.Commit();
            }
        }

        public void SCFirberConnecter(Direction direction)
        {
            Point3d insrtPoint = new Point3d(200, 0, 0);

            Double[,] points = new Double[,] { { 10.5, -4 }, { 30.5, -4 }, { 30.5, 4 }, { 10.5, 4 } };
            ObjectId objectId = UserPolyline(points);

            Double[,] points1 = new Double[,] { { 10.5, 1 }, { 5.5, 1 }, { 4.5, 0.6 }, { 4.5, -0.6 }, { 5.5, -1 }, { 10.5, -1 } };
            ObjectId objectId1 = UserPolyline(points1);
            SetColor(objectId1, ColorIndex.Blue);

            string str = "SC/APC";
            Point3d textPosition = new Point3d(10, 12, 0);
            ObjectId objectId2 = Text(str, textPosition);
            if (direction == Direction.Right)
            {
                Rotation(objectId, Math.PI);
                Move(objectId, insrtPoint);
                Rotation(objectId1, Math.PI);
                Move(objectId1, insrtPoint);
                Move(objectId2, new Point3d(160, 0, 0));
            }
        }

        public void LCFirberConnecter(Direction direction)
        {
            Point3d insrtPoint = new Point3d(200, 0, 0);

            Double[,] points = new Double[,] { { 10.5, -4 }, { 30.5, -4 }, { 30.5, 4 }, { 10.5, 4 } };
            ObjectId objectId = UserPolyline(points);

            Double[,] points1 = new Double[,] { { 10.5, 1 }, { 5.5, 1 }, { 4.5, 0.6 }, { 4.5, -0.6 }, { 5.5, -1 }, { 10.5, -1 } };
            ObjectId objectId1 = UserPolyline(points1);
            SetColor(objectId1, ColorIndex.Blue);

            string str = "LC/APC";
            Point3d textPosition = new Point3d(10, 12, 0);
            ObjectId objectId2 = Text(str, textPosition);

            Double[,] points2 = new Double[,] { { 12.5, 4 }, { 23.5, 12 }, { 24.3, 11 }, { 14.5, 4 } };
            ObjectId objectId3 = UserPolyline(points2);

            if (direction == Direction.Right)
            {
                Rotation(objectId, Math.PI);
                Move(objectId, insrtPoint);
                Rotation(objectId1, Math.PI);
                Move(objectId1, insrtPoint);
                Move(objectId2, new Point3d(160, 0, 0));
                Rotation(objectId3, Math.PI);
                Move(objectId3, insrtPoint);
            }
        }
        public void FCFirberConnecter(Direction direction)
        {
            Point3d insrtPoint = new Point3d(200, 0, 0);

            Double[,] points = new Double[,] { { 10.5, -3.6 }, { 10.5, 3.6 }, { 11.2, 4.3 }, { 11.2, -4.3 } };
            ObjectId objectId = UserPolyline(points);

            Double[,] points1 = new Double[,] { { 11.2, 4.3 }, { 11.2, -4.3 }, { 14.5, -4.3 }, { 14.5, 4.3 } };
            ObjectId objectId1 = UserPolyline(points1);

            Double[,] points2 = new Double[,] { { 14.5, -8 }, { 14.8, 8 }, { 22.5, 8 }, { 22.5, -8 } };
            ObjectId objectId2 = UserPolyline(points2);

            Double[,] points3 = new Double[,] { { 22.5, -5.8 }, { 22.5, 5.8 }, { 33.5, 5.8 }, { 33.5, -5.8 } };
            ObjectId objectId3 = UserPolyline(points3);

            Double[,] points4 = new Double[,] { { 33.5, -5.8 }, { 33.5, 5.8 }, { 42.5, 3.6 }, { 42.5, -3.6 } };
            ObjectId objectId4 = UserPolyline(points4);

            Double[,] points5 = new Double[,] { { 10.5, 1 }, { 5.5, 1 }, { 4.5, 0.6 }, { 4.5, -0.6 }, { 5.5, -1 }, { 10.5, -1 } };
            ObjectId objectId5 = UserPolyline(points5);
            SetColor(objectId5, ColorIndex.Blue);

            string str = "FC/APC";
            Point3d textPosition = new Point3d(10, 12, 0);
            ObjectId objectId6 = Text(str, textPosition);
            if (direction == Direction.Right)
            {
                Rotation(objectId, Math.PI);
                Move(objectId, insrtPoint);

                Rotation(objectId1, Math.PI);
                Move(objectId1, insrtPoint);

                Rotation(objectId2, Math.PI);
                Move(objectId2, insrtPoint);

                Rotation(objectId3, Math.PI);
                Move(objectId3, insrtPoint);

                Rotation(objectId4, Math.PI);
                Move(objectId4, insrtPoint);

                Rotation(objectId5, Math.PI);
                Move(objectId5, insrtPoint);

                Move(objectId6, new Point3d(160, 0, 0));
            }
        }

        public void DustCap(Direction direction, DustCapType dustCape)
        {

            Point3d insrtPoint = new Point3d(200, 0, 0);

            Double[,] points = new Double[,] { { 0, -4.5 }, { 0, 4.5 }, { 3.5, 4.5 }, { 3.5, -4.5 } };
            ObjectId objectId = UserPolyline(points);

            Double[,] points1 = new Double[,] { { 3.5, -2.3 }, { 3.5, 2.3 }, { 10.5, 2.3 }, { 10.5, -2.3 } };
            ObjectId objectId1 = UserPolyline(points1);

            ObjectId objectId2 = ObjectId.Null;

            if (dustCape == DustCapType.LongTail)
            {
                //获取当前文档和数据库
                Document acDoc = Application.DocumentManager.MdiActiveDocument;
                Database acCurDb = acDoc.Database;

                //开始一个事务
                using (Transaction acTrans = acCurDb.TransactionManager.StartTransaction())
                {
                    //以读取的方式打开块表
                    BlockTable acBlkTbl;
                    acBlkTbl = acTrans.GetObject(acCurDb.BlockTableId, OpenMode.ForRead) as BlockTable;

                    //以写入的方式打开块表记录模型空间
                    BlockTableRecord acBlkTblRec;
                    acBlkTblRec = acTrans.GetObject(acBlkTbl[BlockTableRecord.ModelSpace], OpenMode.ForWrite) as BlockTableRecord;

                    // Define the fit points for the spline
                    Point3dCollection ptColl = new Point3dCollection();
                    ptColl.Add(new Point3d(7,  - 2.3, 0));
                    ptColl.Add(new Point3d(12, -26.5, 0));
                    ptColl.Add(new Point3d(62.5, - 26.5, 0));
                    ptColl.Add(new Point3d(71.3, + 0, 0));

                    // Get a 3D vector from the point (0.5,0.5,0)
                    Vector3d vecTan = new Point3d(0, 0, 0).GetAsVector();

                    // Create a spline through (0, 0, 0), (5, 5, 0), and (10, 0, 0) with a
                    // start and end tangency of (0.5, 0.5, 0.0)
                    using (Spline acSpline = new Spline(ptColl, vecTan, vecTan, 4, 0.0))
                    {
                        // Add the new object to the block table record and the transaction
                        acBlkTblRec.AppendEntity(acSpline);
                        acTrans.AddNewlyCreatedDBObject(acSpline, true);
                        objectId2 = acSpline.ObjectId;
                    }
                    //把新对象保存到数据库
                    acTrans.Commit();
                }
            }

            if (direction == Direction.Right)
            {
                Rotation(objectId, Math.PI);
                Move(objectId, insrtPoint);
                Rotation(objectId1, Math.PI);
                Move(objectId1, insrtPoint);
                if (dustCape == DustCapType.LongTail)
                {
                    Rotation(objectId2, Math.PI);
                    Move(objectId2, insrtPoint);
                }
            }
        }
        
        public ObjectId Text(string str, Point3d insertPosition)
        {
            ObjectId objectId;
            //获取当前文档和数据库
            Document acDoc = Application.DocumentManager.MdiActiveDocument;
            Database acCurDb = acDoc.Database;

            //开始一个事务
            using (Transaction acTrans = acCurDb.TransactionManager.StartTransaction())
            {
                //以读取的方式打开块表
                BlockTable acBlkTbl;
                acBlkTbl = acTrans.GetObject(acCurDb.BlockTableId, OpenMode.ForRead) as BlockTable;

                //以写入的方式打开块表记录模型空间
                BlockTableRecord acBlkTblRec;
                acBlkTblRec = acTrans.GetObject(acBlkTbl[BlockTableRecord.ModelSpace], OpenMode.ForWrite) as BlockTableRecord;


                //创建一个多线段
                using (MText acMText =  new MText())
                {
                    acMText.Location = insertPosition;
                    acMText.Height = 3.5;
                    acMText.Contents = str;

                    //把新对象添加到块表记录和事务
                    acBlkTblRec.AppendEntity(acMText);
                    acTrans.AddNewlyCreatedDBObject(acMText, true);
                    objectId = acMText.ObjectId;
                }

                //把新对象保存到数据库
                acTrans.Commit();
            }
            return objectId;
        }

        public void Notes()
        {
            Point3d InsertPosition = new Point3d(2, -36, 0);
            string str = "技术要求：\r\n" +
                        "1、0.9mm套管;\r\n" +
                        "2、RL > 60dB；\r\n" +
                        "3、IL < 0.2dB/头;\r\n" +
                        "4、LC接头符合YD/T 1272.1-2018；SC接头符合YD/T 1272.3-2015；\r\n" +
                        "5、光纤类型G652D;\r\n" +
                        "6、光纤连接器断面需要配备防尘帽。\r\n";

            Text(str, InsertPosition);
        }

        public void FirberLine()
        {
            Double[,] points = new Double[,] { { 30.5, 0 }, { 169.5, 0 } };
            UserPolyline(points);
        }
    }
    public class FirberJumper
    {
        [CommandMethod("InsertFirberJumper")]
        public void InsertFirberJumper()
        {
            Drawer drawer = new Drawer();
            drawer.FCFirberConnecter(Direction.Left);
            drawer.DustCap(Direction.Left, DustCapType.Normal);
            drawer.FCFirberConnecter(Direction.Right);
            drawer.DustCap(Direction.Right, DustCapType.LongTail);
            drawer.FirberLine();
            drawer.Notes();
        }
    }

}
