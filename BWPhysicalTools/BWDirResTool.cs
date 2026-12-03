using System;
using System.Collections.Generic;
using System.Text;

using BWNSDataset;
//using BWNSUtility;  // for debugLog()

///
///     Number  Date        Developer   Update
///     1       5/6/2013    SW          Add X-coil toolface correction
///     2       8/10/2013   SW          Add distance and temperature correction

namespace BWNSPhysicalTools
{
    public class BWDirResTool
    {
        # region Distance table
        //private static int numOfRows = 13;
        //private static double[,] distTable =
        //{   //  Rt	    1	            1.5	            2	            2.5	            3	            3.5	            4	            4.5	            5	            5.5	            6	            6.5	            7	            7.5	            8
        //    {   0.1,    1.74798E-06,	1.28774E-06,	8.80252E-07,	5.88157E-07,	3.93762E-07,	2.67802E-07,	1.85574E-07,	1.31625E-07,	9.52161E-08,	6.98767E-08,	5.26005E-08,	4.00244E-08,	3.11346E-08,	2.43812E-08,	1.94122E-08},
        //    {   0.2,	1.65023E-06,	1.15457E-06,	7.74297E-07,	5.15305E-07,	3.46015E-07,	2.36723E-07,	1.65180E-07,	1.18011E-07,	8.59540E-08,	6.34592E-08,	4.80584E-08,	3.67561E-08,	2.87359E-08,	2.25971E-08,	1.80652E-08},
        //    {   0.5,	1.28999E-06,	8.75226E-07,	5.83737E-07,	3.91268E-07,	2.66129E-07,	1.84824E-07,	1.30949E-07,	9.49632E-08,	7.01315E-08,	5.23996E-08,	4.01610E-08,	3.10279E-08,	2.45001E-08,	1.94260E-08,	1.56557E-08},
        //    {   1,	    9.22989E-07,	6.27943E-07,	4.23534E-07,	2.88301E-07,	1.99464E-07,	1.40935E-07,	1.01515E-07,	7.47898E-08,	5.60430E-08,	4.23989E-08,	3.29093E-08,	2.56982E-08,	2.05081E-08,	1.64052E-08,	1.33369E-08},
        //    {   2,	    5.92375E-07,	4.08244E-07,	2.80265E-07,	1.94583E-07,	1.37391E-07,	9.90414E-08,	7.27133E-08,	5.45649E-08,	4.15912E-08,	3.19283E-08,	2.51626E-08,	1.99037E-08,	1.60940E-08,	1.30159E-08,	1.06987E-08},
        //    {   5,	    2.91302E-07,	2.04811E-07,	1.44052E-07,	1.02634E-07,	7.43987E-08,	5.50460E-08,	4.14348E-08,	3.18711E-08,	2.48636E-08,	1.94647E-08,	1.56779E-08,	1.26291E-08,	1.04134E-08,	8.55791E-09,	7.15366E-09},
        //    {   10,	    1.59675E-07,	1.13725E-07,	8.12283E-08,	5.88254E-08,	4.33595E-08,	3.26230E-08,	2.49585E-08,	1.95199E-08,	1.54711E-08,	1.22691E-08,	1.00380E-08,	8.18983E-09,	6.85224E-09,	5.69728E-09,	4.82412E-09},
        //    {   20,	    8.44461E-08,	6.07393E-08,	4.39014E-08,	3.21959E-08,	2.40412E-08,	1.83297E-08,	1.42064E-08,	1.12644E-08,	9.04645E-09,	7.25079E-09,	6.01186E-09,	4.95936E-09,	4.20299E-09,	3.53060E-09,	3.02437E-09},
        //    {   50,	    3.51688E-08,	2.55119E-08,	1.86383E-08,	1.38226E-08,	1.04427E-08,	8.06027E-09,	6.32597E-09,	5.08171E-09,	4.13422E-09,	3.36413E-09,	2.81815E-09,	2.35825E-09,	2.01922E-09,	1.71860E-09,	1.48803E-09},
        //    {   100,	1.78611E-08,	1.30064E-08,	9.55245E-09,	7.12021E-09,	5.40876E-09,	4.20199E-09,	3.32644E-09,	2.68633E-09,	2.20037E-09,	1.84370E-09,	1.53353E-09,	1.31037E-09,	1.11423E-09,	9.65539E-10,	8.35607E-10},
        //    {   200,	9.00737E-09,	6.57477E-09,	4.84856E-09,	3.62310E-09,	2.76286E-09,	2.16116E-09,	1.73882E-09,	1.40176E-09,	1.15450E-09,	1.06286E-09,	8.45745E-10,	7.64938E-10,	6.22589E-10,	5.65676E-10,	4.80041E-10},
        //    {   500,	3.62295E-09,	2.65076E-09,	1.97025E-09,	1.46840E-09,	1.12778E-09,	9.05036E-10,	7.89539E-10,	6.15956E-10,	5.12711E-10,	6.66564E-10,	4.60165E-10,	4.87752E-10,	3.46573E-10,	3.58835E-10,	2.86344E-10},
        //    {   1000,	1.81490E-09,	1.33250E-09,	1.00951E-09,	7.40441E-10,	5.79430E-10,	4.99966E-10,	5.17890E-10,	3.77942E-10,	3.19816E-10,	5.86314E-10,	3.69487E-10,	4.32165E-10,	2.82562E-10,	3.16874E-10,	2.44258E-10}
        //};

        // instead the table above, we use linear eqautions. Vx = 10^(k*d + b)
        private static double[,] dist_h2l_kbTable =
        {   //  Rt	    k	        b	       
            {   0.1,    -0.3220,	-5.4115},
            {   0.2,	-0.3182,	-5.4747},
            {   0.5,	-0.3068,	-5.6202},
            {   1,	    -0.2928,	-5.7875},
            {   2,	    -0.2762,	-6.0001},
            {   5,	    -0.2543,	-6.3328},
            {   10,	    -0.2401,	-6.6102},
            {   20,	    -0.2287,	-6.9002},
            {   50,	    -0.2180,	-7.2936},
            {   100,	-0.2125,	-7.5948},
            {   200,	-0.2077,	-7.8989},
            {   500,	-0.1949,	-8.3157},
            {   1000,	-0.1664,	-8.6631}
        };
        private static double[,] dist_l2h_kbTable =
        {   //  Rt	    k	        b	       
            {   0.1,    -1.1014,	-4.8776},
            {   0.2,	-0.8718,	-4.8816},
            {   0.5,	-0.6201,	-5.1511},
            {   1,	    -0.4912,	-5.4170},
            {   2,	    -0.4003,	-5.7148},
            {   5,	    -0.3217,	-6.1462},
            {   10,	    -0.2843,	-6.5088},
            {   20,	    -0.2595,	-6.9463}
        };

        // temperature correction, 
        //  c(T) = (-0.0054 * T + 1.8541) / f_T,    f_T = 1.707 for BWRX-1
        // Vx_T = Vx * c(T)
        # endregion

        // 11 elements: time, max, min, d0, ..., d7
        private const int numOfDecodedData = 11;
        private double[] decodedData;

        // 11 elements: time, dr0, ..., dr7, theta, distance
        private const int numOfImageData = 11;
        private double[] imageData;

        public const double HTFOffset = 135;    // degree, offset from regular resistivity 0 toolface
        public const double MeasOffset = 0.28;   // meter, offset to regular resistivity measurement point

        public BWDirResTool()
        {
            decodedData = null;
            imageData = null;
        }

        public void SetData(String name, double time, double value)
        {
            if (decodedData == null || decodedData.Length != numOfDecodedData)
            {
                initDecodedData();
            }

            //String msg = String.Format("Info: BWDirResTool::SetData(): name: {0}, time: {1}, value: {2}", name, time, value);
            //BWUtility.DebugLog(msg);

            switch (name.ToUpper())
            {
                case "MAXDAT":
                    initDecodedData();
                    decodedData[0] = time;
                    decodedData[1] = value; 
                    break;
                case "MINDAT": decodedData[2] = value; break;
                case "XDATA0": decodedData[3] = value; break;
                case "XDATA1": decodedData[4] = value; break;
                case "XDATA2": decodedData[5] = value; break;
                case "XDATA3": decodedData[6] = value; break;
                case "XDATA4": decodedData[7] = value; break;
                case "XDATA5": decodedData[8] = value; break;
                case "XDATA6": decodedData[9] = value; break;
                case "XDATA7": 
                    decodedData[10] = value;
                    decoded2image();
                    break;
                default: break;
            }

            //String msg = String.Format("Info: BWDirResTool::SetData(): decodedData");
            //foreach (double d in decodedData) msg += "," + d.ToString("F2");
            //BWUtility.DebugLog(msg);
            //if (imageData != null)
            //{
            //    msg = String.Format("Info: BWDirResTool::SetData(): imageData");
            //    foreach (double d in imageData) msg += "," + d.ToString("F2");
            //    BWUtility.DebugLog(msg);
            //}
        }

        public double[] GetData()
        {
            if (validateImageData() == false) return null;
            return imageData;
        }

        /// <summary>
        /// calculate distance to boundary
        /// </summary>
        /// <param name="fR">formation resistivity</param>
        /// <param name="Vx">amplitude = (max - min)/2</param>
        /// <param name="caliFact">calibration factor</param>
        /// <returns>unit is ft</returns>
        public static double CalculateDistance(bool h2l, double formResi, double Vx, double caliFact)
        {
            if (Vx <= 0 || caliFact <= 0) return 100;

            int numOfRows = 0;
            double[,] kbTable = null;

            // for test
            //formResi = 0.8;
            //Vx = 0.197;
            //caliFact = 2.02e-7;

            // select table, high to low or low to high
            if (h2l == true)
            {
                kbTable = dist_h2l_kbTable;
                numOfRows = 13;
            }
            else
            {
                kbTable = dist_l2h_kbTable;
                numOfRows = 8;
            }

            int index1 = 0;
            int index2 = numOfRows - 1;

            // find index1 and index2 based on formResi
            if (formResi < kbTable[0, 0])
            {
                index1 = 0; 
                index2 = 1;
            }
            else if (formResi >= kbTable[numOfRows - 1, 0])
            {
                index1 = numOfRows - 2; 
                index2 = numOfRows - 1;
            }
            else
            {
                for (int i = 0; i < numOfRows - 1; i++)
                {
                    if (formResi >= kbTable[i, 0] && formResi < kbTable[i + 1, 0])
                    {
                        index1 = i;
                        index2 = i + 1;
                    }
                }
            }

            // calcualte d1 and d2
            double k1 = kbTable[index1, 1];
            double b1 = kbTable[index1, 2];
            double d1 = (Math.Log10(Vx * caliFact) - b1) / k1;
            double k2 = kbTable[index2, 1];
            double b2 = kbTable[index2, 2];
            double d2 = (Math.Log10(Vx * caliFact) - b2) / k2;

            // interpolate
            double d = d1;
            if (index2 > index1) d = d1 + (d2 - d1) / (kbTable[index2, 0] - kbTable[index1, 0]) * (formResi - kbTable[index1, 0]);

            return d;
        }

        /// <summary>
        /// temperature correction for distance to boundary
        /// </summary>
        /// <param name="h2l"></param>
        /// <param name="formResi"></param>
        /// <param name="Vx"></param>
        /// <param name="caliFact"></param>
        /// <param name="T"></param>
        /// <param name="tempFact"></param>
        /// <returns>unit is feet</returns>
        public static double CalculateDistance(bool h2l, double formResi, double Vx, double caliFact, double T, double tempFact)
        {
            if (tempFact == 0.0) tempFact = 1.707;
            double c = (-0.0054 * T + 1.8541) / tempFact;
            Vx = Vx * c;

            return CalculateDistance(h2l, formResi, Vx, caliFact);
        }

        private void initDecodedData()
        {
            if (decodedData == null || decodedData.Length != numOfDecodedData)
            {
                decodedData = new double[numOfDecodedData];
            }

            for (int i = 0; i < decodedData.Length; i++) decodedData[i] = BWDataset.NO_READING;
        }
        private bool validateDecodedData()
        {   
            if (decodedData == null || decodedData.Length != numOfDecodedData)
            {
                return false;
            }

            for (int i = 0; i < decodedData.Length; i++)
            {
                if (BWDataset.IsNoReading(decodedData[i])) return false;
            }

            return true;
        }
        private void initImageData()
        {
            if (imageData == null || imageData.Length != numOfImageData)
            {
                imageData = new double[numOfImageData];
            }

            for (int i = 0; i < imageData.Length; i++) imageData[i] = BWDataset.NO_READING;
        }
        private bool validateImageData()
        {
            if (imageData == null || imageData.Length != numOfImageData)
            {
                return false;
            }

            for (int i = 0; i < imageData.Length; i++)
            {
                if (BWDataset.IsNoReading(imageData[i])) return false;
            }

            return true;
        }

        private void decoded2image()
        {
            if (validateDecodedData() == false) return;
            if (imageData == null || imageData.Length != numOfImageData) initImageData();

            int n = numOfImageData - 3;     // = 8

            // time
            imageData[0] = decodedData[0];

            // 8 dirRes data
            for (int i = 1; i < n+1; i++)
            {
                imageData[i] = decodedData[2] + (decodedData[1] - decodedData[2]) * decodedData[i + 2] / 255;
            }

            // minus average
            double average = 0;
            for (int i = 1; i < n+1; i++) average += imageData[i];
            average /= n;
            //for (int i = 1; i < n+1; i++) imageData[i] -= average;

            // since x-coil is 135 degree from regular resistivity 0 toolface, the imageData is rotated by 135 degree
            double[] tempOld = new double[n];
            Array.Copy(imageData, 1, tempOld, 0, n);
            double[] tempNew = new double[n];
            for (int i = 0; i < n; i++)
            {
                tempNew[i] = tempOld[(i + 5) % n];
            }
            Array.Copy(tempNew, 0, imageData, 1, n);

            // theta
            double[] x = new double[n+1];
            double[] y = new double[n+1];

            for (int j = 0; j < n; j++)
            {
                x[j] = j * 2.0 * Math.PI / n;
                y[j] = imageData[j + 1];
            }
            x[n] = 2.0 * Math.PI;
            y[n] = y[0];

            double alpha = 0;
            double theta = 0;
            BWNSUtility.BWMath.LeastSquareSineCurve(n+1, x, y, out alpha, out theta);
            double toolface = 90 - theta * 180 / Math.PI;
            toolface %= 360;
            if (toolface < 0) toolface += 360;

            imageData[9] = toolface;

            // distance, can't calculate here
            imageData[10] = 0;
        }
    }
}
