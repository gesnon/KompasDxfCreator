using Kompas6API5;
using Kompas6Constants;
using KompasAPI7;
using System;
using System.Drawing;

namespace KompasDxfCreator
{
    public static  class CleanGarbage
    {

        public static void CleanGab(IKompasDocument2D doc2DApi7old, ksDocument2D ksdoc2DApi5old, ref IKompasDocument2D doc2DApi7new, ref ksDocument2D ksdoc2DApi5new, bool sgib_punktir)
        {
            IDrawingContainer drawingContainer = GetDrawingContainer(doc2DApi7new);
            IDrawingContainer drawingContainer2 = GetDrawingContainer(doc2DApi7old);
            while (drawingContainer2.MacroObjects.Count != 0)
            {
                foreach (IMacroObject macroObject in drawingContainer2.MacroObjects)
                {
                    ksdoc2DApi5old.ksDestroyObjects(macroObject.Reference);
                }
            }

            int num = 0;
            foreach (IDrawingContour drawingContour3 in drawingContainer2.DrawingContours)
            {
                if (drawingContour3.Style == 1)
                {
                    num++;
                    IDrawingContour drawingContour2 = drawingContainer.DrawingContours.Add();
                    IContour contour = (IContour)drawingContour3;
                    IContour contour2 = (IContour)drawingContour2;
                    contour2.CopySegments((dynamic)contour.TmpObjects, true);
                    drawingContour2.Update();
                    int g = ksdoc2DApi5old.ksDecomposeObj(drawingContour2.Reference, 0, 0.20000000298023224, 0);
                    ksdoc2DApi5new.ksStoreTmpGroup(g);
                    ksdoc2DApi5new.ksDeleteObj(drawingContour2.Reference);
                }
            }

            Point point = default(Point);
            Point point2 = default(Point);
            foreach (ILineSegment lineSegment3 in drawingContainer2.LineSegments)
            {
                if (lineSegment3.Style == 1 || (lineSegment3.Style == 8 && sgib_punktir))
                {
                    point.X = (int)lineSegment3.X1;
                    point.Y = (int)lineSegment3.Y1;
                    point2.X = (int)lineSegment3.X2;
                    point2.Y = (int)lineSegment3.Y2;
                    num++;
                    ILineSegment lineSegment2 = drawingContainer.LineSegments.Add();
                    if (lineSegment3.Style != 1)
                    {
                        lineSegment2.Style = 8;
                    }

                    lineSegment2.X1 = lineSegment3.X1;
                    lineSegment2.X2 = lineSegment3.X2;
                    lineSegment2.Y1 = lineSegment3.Y1;
                    lineSegment2.Y2 = lineSegment3.Y2;
                    lineSegment2.Update();
                }
            }

            foreach (IRectangle rectangle3 in drawingContainer2.Rectangles)
            {
                num++;
                if (rectangle3.Style == 1)
                {
                    IRectangle rectangle2 = drawingContainer.Rectangles.Add();
                    rectangle2.X = rectangle3.X;
                    rectangle2.Y = rectangle3.Y;
                    rectangle2.Height = rectangle3.Height;
                    rectangle2.Width = rectangle3.Width;
                    rectangle2.Angle = rectangle3.Angle;
                    rectangle2.Update();
                    int g2 = ksdoc2DApi5old.ksDecomposeObj(rectangle2.Reference, 0, 0.20000000298023224, 0);
                    ksdoc2DApi5new.ksStoreTmpGroup(g2);
                    ksdoc2DApi5new.ksDeleteObj(rectangle2.Reference);
                }
            }

            Point point3 = default(Point);
            Point point4 = default(Point);
            foreach (IArc arc3 in drawingContainer2.Arcs)
            {
                num++;
                if (arc3.Style == 1)
                {
                    point3.X = (int)arc3.X1;
                    point3.Y = (int)arc3.Y1;
                    point4.X = (int)arc3.X2;
                    point4.Y = (int)arc3.Y2;
                    IArc arc2 = drawingContainer.Arcs.Add();
                    arc2.X1 = arc3.X1;
                    arc2.X2 = arc3.X2;
                    arc2.Y1 = arc3.Y1;
                    arc2.Y2 = arc3.Y2;
                    arc2.Radius = arc3.Radius;
                    arc2.Xc = arc3.Xc;
                    arc2.Yc = arc3.Yc;
                    arc2.Direction = arc3.Direction;
                    arc2.Update();
                }
            }

            foreach (ICircle circle3 in drawingContainer2.Circles)
            {
                num++;
                if (circle3.Style == 1)
                {
                    ICircle circle2 = drawingContainer.Circles.Add();
                    circle2.Xc = circle3.Xc;
                    circle2.Yc = circle3.Yc;
                    circle2.Radius = circle3.Radius;
                    circle2.Update();
                }
            }

            foreach (IEllipse ellipsis in drawingContainer2.Ellipses)
            {
                num++;
                if (ellipsis.Style == 1)
                {
                    IEllipse ellipse2 = drawingContainer.Ellipses.Add();
                    ellipse2.Xc = ellipsis.Xc;
                    ellipse2.Yc = ellipsis.Yc;
                    ellipse2.Angle = ellipsis.Angle;
                    ellipse2.SemiAxisA = ellipsis.SemiAxisA;
                    ellipse2.SemiAxisB = ellipsis.SemiAxisB;
                    ellipse2.SemiAxisB = ellipsis.SemiAxisB;
                    ellipse2.Update();
                }
            }

            Point point5 = default(Point);
            Point point6 = default(Point);
            foreach (IEllipseArc ellipseArc3 in drawingContainer2.EllipseArcs)
            {
                num++;
                if (ellipseArc3.Style == 1)
                {
                    IEllipseArc ellipseArc2 = drawingContainer.EllipseArcs.Add();
                    ellipseArc2.Xc = ellipseArc3.Xc;
                    ellipseArc2.Yc = ellipseArc3.Yc;
                    ellipseArc2.Angle = ellipseArc3.Angle;
                    ellipseArc2.Angle1 = ellipseArc3.Angle1;
                    ellipseArc2.Angle2 = ellipseArc3.Angle2;
                    ellipseArc2.Direction = ellipseArc3.Direction;
                    ellipseArc2.SemiAxisA = ellipseArc3.SemiAxisA;
                    ellipseArc2.SemiAxisB = ellipseArc3.SemiAxisB;
                    ellipseArc2.T1 = ellipseArc3.T1;
                    ellipseArc2.T2 = ellipseArc3.T2;
                    ellipseArc2.Update();
                    double num2 = 0.0;
                    double num3 = 0.0;
                    double num4 = 0.0;
                    double num5 = 0.0;
                    num2 = ellipseArc2.SemiAxisA * Math.Cos(ellipseArc2.T1);
                    num3 = ellipseArc2.SemiAxisB * Math.Sin(ellipseArc2.T1);
                    num4 = ellipseArc2.SemiAxisA * Math.Cos(ellipseArc2.T2);
                    num5 = ellipseArc2.SemiAxisB * Math.Sin(ellipseArc2.T2);
                    double num6 = Math.Sqrt(num3 * num3 + num2 * num2);
                    double num7 = Math.Sqrt(num5 * num5 + num4 * num4);
                    double num8 = Math.Acos(num2 / num6);
                    num8 = num8 * 180.0 / 3.14;
                    double num9 = Math.Acos(num4 / num7);
                    num9 = num9 * 180.0 / 3.14;
                    double num10 = 0.0;
                    double num11 = 0.0;
                    double num12 = 0.0;
                    if (ellipseArc2.Angle1 % 360.0 <= 180.0)
                    {
                        num10 = ellipseArc2.Xc + num6 * Math.Cos((num8 + ellipseArc2.Angle) * 3.14 / 180.0);
                        num11 = ellipseArc2.Yc + num6 * Math.Sin((num8 + ellipseArc2.Angle) * 3.14 / 180.0);
                    }
                    else
                    {
                        num10 = ellipseArc2.Xc - num6 * Math.Cos((num8 + ellipseArc2.Angle) * 3.14 / 180.0);
                        num11 = ellipseArc2.Yc - num6 * Math.Sin((num8 + ellipseArc2.Angle) * 3.14 / 180.0);
                    }

                    double num13 = 0.0;
                    if (ellipseArc2.Angle2 % 360.0 <= 180.0)
                    {
                        num13 = ellipseArc2.Xc + num7 * Math.Cos((num9 + ellipseArc2.Angle) * 3.14 / 180.0);
                        num12 = ellipseArc2.Yc + num7 * Math.Sin((num9 + ellipseArc2.Angle) * 3.14 / 180.0);
                    }
                    else
                    {
                        num13 = ellipseArc2.Xc - num7 * Math.Cos((num9 + ellipseArc2.Angle) * 3.14 / 180.0);
                        num12 = ellipseArc2.Yc - num7 * Math.Sin((num9 + ellipseArc2.Angle) * 3.14 / 180.0);
                    }

                    point5.X = (int)num10;
                    point5.Y = (int)num11;
                    point6.X = (int)num13;
                    point6.Y = (int)num12;
                }
            }

            Point point7 = default(Point);
            Point point8 = default(Point);
            foreach (INurbs nurbse in drawingContainer2.Nurbses)
            {
                num++;
                if (nurbse.Style == 1)
                {
                    nurbse.GetPoint(0, out var X, out var Y, out var _);
                    nurbse.GetPoint(nurbse.PointsCount - 1, out var X2, out var Y2, out var _);
                    point7.X = (int)X;
                    point7.Y = (int)Y;
                    point8.X = (int)X2;
                    point8.Y = (int)Y2;
                    INurbs nurbs2 = drawingContainer.Nurbses.Add();
                    nurbse.GetNurbsParams(out var Points, out var Weight3, out var Knots);
                    nurbs2.SetNurbsParams(Points, Weight3, Knots, nurbse.Degree, nurbse.Closed);
                    nurbs2.Update();
                }
            }
        }

        public static IDrawingContainer GetDrawingContainer(IKompasDocument2D doc)
        {
            if (doc != null)
            {
                ViewsAndLayersManager viewsAndLayersManager = doc.ViewsAndLayersManager;
                if (viewsAndLayersManager != null)
                {
                    IViews views = viewsAndLayersManager.Views;
                    if (views != null)
                    {
                        foreach (IView item in views)
                        {
                            IViewDesignation viewDesignation = (IViewDesignation)item;
                            IAssociationView associationView = null;
                            if (item != null && item is IAssociationView)
                            {
                                associationView = (IAssociationView)item;
                            }

                            if (associationView != null && associationView.Unfold)
                            {
                                return (IDrawingContainer)item;
                            }
                        }
                    }

                    foreach (IView item2 in views)
                    {
                        IViewDesignation viewDesignation2 = (IViewDesignation)item2;
                        if (item2 != null && viewDesignation2 != null && item2.ViewType == LtViewType.vt_Normal && viewDesignation2.ShowUnfold)
                        {
                            return (IDrawingContainer)item2;
                        }
                    }

                    if (views != null)
                    {
                        IView activeView = views.ActiveView;
                        if (activeView != null)
                        {
                            return (IDrawingContainer)activeView;
                        }
                    }
                }
            }

            return null;
        }
    }
}
