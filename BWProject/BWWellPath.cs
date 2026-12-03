using System;
using System.Collections.Generic;
using System.Text;

using BWNSUtility;

namespace BWNSProject
{
    //[Serializable]
    //public struct BasicSurvey
    //{
    //    public double Md;
    //    public double Inc;     // degree
    //    public double Azi;     // degree
    //    public int Type;

    //    public BasicSurvey(double md, double inc, double azi, int type)
    //    {
    //        Md = md;
    //        Inc = inc;
    //        Azi = azi;
    //        Type = type;
    //    }
    //}

    //[Serializable]
    //public struct Location
    //{
    //    public double NS;
    //    public double EW;
    //    public double Tvd;

    //    public Location(double ns, double ew, double tvd)
    //    {
    //        NS = ns;
    //        EW = ew;
    //        Tvd = tvd;
    //    }
    //}

    [Serializable]
    public class BWWellPath
    {
        public static Point3D SurveyToLocation(BasicSurvey s1, BasicSurvey s2)
        {
            Point3D location = new Point3D(0, 0, 0);

            double a1 = s1.Incl * Math.PI / 180;
            double b1 = s1.Azim * Math.PI / 180;
            double a2 = s2.Incl * Math.PI / 180;
            double b2 = s2.Azim * Math.PI / 180;
            double md = s2.Md - s1.Md;

            double dogleg = 0;

            dogleg = Math.Cos(a2 - a1) - Math.Sin(a1) * Math.Sin(a2) * (1 - Math.Cos(b2 - b1));
            dogleg = Math.Acos(dogleg);

            System.Diagnostics.Debug.WriteLine("dogleg = " + dogleg * 180 / Math.PI);

            double rf = 1;
            if (dogleg * 180 / Math.PI >= 0.001) rf = (2 / dogleg) * Math.Tan(dogleg / 2);
            else rf = 1;        // dogleg = 0.001 degree, rf = 1.00000000002538 

            location.NS = 0.5 * md * (Math.Sin(a1) * Math.Cos(b1) + Math.Sin(a2) * Math.Cos(b2)) * rf;
            location.EW = 0.5 * md * (Math.Sin(a1) * Math.Sin(b1) + Math.Sin(a2) * Math.Sin(b2)) * rf;
            location.Tvd = 0.5 * md * (Math.Cos(a1) + Math.Cos(a2)) * rf;

            return location;
        }

    }
}
