using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

using BWNSDataset;
using BWNSUtility;
using BWNSDB;

///
///     Number  Date        Developer   Update
///     1       2/18/2013   SW          handle multiple columns for datasets to process 
///     2       6/13/2013   SW          add option to interpolate missing data 

namespace BWNSGraphView
{
    public partial class BWDataProcessingDlg : Form
    {
        private enum BWEnumAlgorithm
        {
            Median,
            MedianFilter,
        }

        public BWGraphViewData GvData;

        private List<BWDataset> datasetList;
        private BWEnumAlgorithm algorithm;

        public List<BWDataset> DatasetList
        {
            get { return datasetList; }
            set { datasetList = value; }
        }

        private List<BWDataset> origDatasetList;    // keep a copy

        public BWDataProcessingDlg()
        {
            InitializeComponent();

            GvData = null;
            datasetList = null;
        }

        private void BWDataProcessingDlg_Load(object sender, EventArgs e)
        {
            if (datasetList == null || datasetList.Count == 0) return;

            datasetList.Sort();

            checkedListBoxDatasets.Items.Clear();
            foreach (BWDataset dataset in datasetList)
            {
                if (dataset == null) continue;

                checkedListBoxDatasets.Items.Add(dataset.Name);
            }

            origDatasetList = CopyDatasetList(datasetList);

            // start and end depths
            double startDepth = datasetList[0].StartDepth;
            double endDepth = datasetList[0].EndDepth;
            textBoxStartDepth.Text = startDepth.ToString("F2");
            textBoxEndDepth.Text = endDepth.ToString("F2");
            comboBoxStep.SelectedIndex = 0;
            comboBoxCutOff.SelectedIndex = 1;
            comboBoxWindowSize.SelectedIndex = 0;

            radioButtonMedianFilter.Checked = true;
        }

        private void radioButtonMedian_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButtonMedian.Checked) algorithm = BWEnumAlgorithm.Median;
            else if (radioButtonMedianFilter.Checked) algorithm = BWEnumAlgorithm.MedianFilter;
            else algorithm = BWEnumAlgorithm.Median;

            showDepths();
        }
        private void showDepths()
        {
            bool show = (algorithm == BWEnumAlgorithm.Median);

            //labelCutOff.Visible = show;
            //comboBoxCutOff.Visible = show;

            // enable/disable depths
            groupBoxDepths.Visible = show;
            groupBoxWindowSize.Visible = !show;

        }

        private void buttonOK_Click(object sender, EventArgs e)
        {
            if (validateInput() == false) return;

            if (checkedListBoxDatasets.CheckedIndices == null || checkedListBoxDatasets.CheckedIndices.Count == 0) return;

            foreach (int i in checkedListBoxDatasets.CheckedIndices)
            {
                if (i < 0 || i >= datasetList.Count) continue;
                if (datasetList[i] == null || datasetList[i].TotalRecords == 0) continue;

                int alg = (algorithm == BWEnumAlgorithm.Median) ? 0 : 1;
                double cutoff = 0;
                if (comboBoxCutOff.SelectedIndex == 0) cutoff = 0;
                else if (comboBoxCutOff.SelectedIndex == 1) cutoff = 0.25;
                else cutoff = 0.49;

                double start = 0;
                double end = 0;
                double step = 0;
                int window = 0;
                if (algorithm == BWEnumAlgorithm.Median)
                {
                    start = double.Parse(textBoxStartDepth.Text);
                    end = double.Parse(textBoxEndDepth.Text);
                    step = double.Parse(comboBoxStep.Text);
                }
                else
                {
                    window = int.Parse(comboBoxWindowSize.Text);
                }

                processDataset(datasetList[i], alg, cutoff, start, end, step, window);
            }

            if (GvData != null) GvData.RefreshPlots();

            if (buttonUndo.Enabled == false) buttonUndo.Enabled = true;
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void buttonUndo_Click(object sender, EventArgs e)
        {
            CopyDatasetList2(origDatasetList, datasetList);

            if (GvData != null)
            {
                GvData.RefreshPlots();
            }

            buttonUndo.Enabled = false;
        }

        // convert and save selected datasets to a LAS file
        private void buttonSaveLAS_Click(object sender, EventArgs e)
        {
            if (checkedListBoxDatasets.CheckedIndices == null || checkedListBoxDatasets.CheckedIndices.Count == 0)
            {
                //MessageBox.Show("Please select datasets to save to LAS file!");
                //String msg = ResourceManager.GetString("String_Please_select_datasets_to_save_to_LAS_file");
                String msg = MyStrings.String_Please_select_datasets_to_save_to_LAS_file;
                MessageBox.Show(msg);
                return;
            }

            SaveFileDialog dlg = new SaveFileDialog();
            dlg.Filter = "Las files (*.las)|*.las";
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                BWLas las = new BWLas(dlg.FileName);
                las.DepthUnit = "M";

                // selected datasetList
                List<BWDataset> selectedDatasetList = new List<BWDataset>();
                foreach (int i in checkedListBoxDatasets.CheckedIndices)
                {
                    selectedDatasetList.Add(datasetList[i]);
                }
                //Add Tvd dataset
                List<BWDataset> sortedSelectedDatasetList = new List<BWDataset>();
                if (selectedDatasetList.Count > 0)
                {
                    if (selectedDatasetList[0] != null && selectedDatasetList[0].TotalRecords > 0)
                    {
                        double[] data = null;
                        int totalRecords = 0;
                        int totalColumns = 0;
                        selectedDatasetList[0].GetData(out totalRecords, out data);
                        totalColumns = data.Length / totalRecords;
                        BWDataset tvdDataSet = new BWDataset();
                        tvdDataSet.Name = "Tvd";
                        tvdDataSet.ValueUnit = "M";
                        tvdDataSet.TotalColumns = 4;
                        tvdDataSet.ColumnNames = new string[] { "Depth", "Tvd", "OnBottom", "IsBad" };
                        for (int i = 0; i < totalRecords; i++)
                        {
                            data[i * totalColumns + 1] = GvData.Project.Md2Tvd(data[i * totalColumns + 0]);
                        }
                        tvdDataSet.SetData(totalRecords, data);
                        selectedDatasetList.Add(tvdDataSet);
                        //Export MD and Tvd firstly
                        sortedSelectedDatasetList.Add(selectedDatasetList[selectedDatasetList.Count-1]);
                        sortedSelectedDatasetList.Add(selectedDatasetList[0]);
                       
                        for (int j = 1; j < selectedDatasetList.Count-1;j++ )
                        {
                            sortedSelectedDatasetList.Add(selectedDatasetList[j]);
                        }
                    }
                }
                //DatasetListToLas(selectedDatasetList, ref las);
                DatasetListToLas(sortedSelectedDatasetList, ref las);
                las.SaveFile(dlg.FileName);

            }
        }

        // the three functions below are used in converting datasets to a LAS file
        public static void DatasetListToLas(List<BWDataset> datasetList, ref BWLas las)
        {
            if (datasetList == null || datasetList.Count == 0 || las == null) return;

            foreach (BWDataset dataset in datasetList)
            {
                if (dataset == null) return;

                // DepthUnit and ValueUnit
                if (dataset.DepthUnit == "") dataset.DepthUnit = "M";
                if (dataset.ValueUnit == "")
                {
                    if (dataset.DataType == BWDataType.typeDataResistivity) dataset.ValueUnit = "OHMM";
                    else if (dataset.DataType == BWDataType.typeDataGamma) dataset.ValueUnit = "API";
                }
            }

            las.Version = 2.0f;

            las.Start = datasetList[0].StartDepth;
            las.Step = datasetList[0].Step;
            las.Stop = datasetList[0].EndDepth;
            las.DepthUnit = datasetList[0].DepthUnit;

            las.CurveInfoList = DatasetListToCurveInfoList(datasetList);
            las.CurveDataList = DatasetListToCurveDataList(datasetList);

        }
        public static List<BWDataPoint> DatasetListToCurveDataList(List<BWDataset> datasetList)
        {
            if (datasetList == null || datasetList.Count == 0) return null;

            List<double[]> dataList = new List<double[]>();
            double[] data = null;
            int totalRecords = 0;
            foreach (BWDataset dataset in datasetList)
            {
                if (dataset == null) return null;
                dataset.GetData(out totalRecords, out data);
                dataList.Add(data);
            }

            List<BWDataPoint> dpList = new List<BWDataPoint>();
            int m = datasetList.Count;
            for (int i = 0; i < datasetList[0].TotalRecords; i++)
            {
                double[] line = new double[m + 1];
                line[0] = datasetList[0][i, 0];         // col 0: depth

                int lastIndex = -1;
                double value = BWDataset.NO_READING;
                for (int j = 0; j < m; j++)
                {   // col 1: value
                    BWDatasetUtility.BinarySearch(dataList[j], datasetList[j].TotalColumns, datasetList[j].TotalRecords, 0, 1, line[0], false, out value, ref lastIndex);

                    line[j + 1] = value;
                }

                BWDataPoint dp = new BWDataPoint(line);
                dpList.Add(dp);
            }

            return dpList;
        }
        public static List<InfoSection> DatasetListToCurveInfoList(List<BWDataset> datasetList)
        {
            if (datasetList == null || datasetList.Count == 0) return null;

            foreach (BWDataset dataset in datasetList)
            {
                if (dataset == null) return null;
            }

            List<InfoSection> curveInfoList = new List<InfoSection>();
            int m = datasetList.Count;

            curveInfoList.Add(new InfoSection("DEPTH", datasetList[0].DepthUnit, "", ""));
            for (int j = 0; j < m; j++) curveInfoList.Add(new InfoSection(datasetList[j].Name, datasetList[j].ValueUnit, "", ""));

            return curveInfoList;
        }

        /// <summary>
        /// This function simply creates a new datasetList and datasets with data of the source datasets.
        /// </summary>
        /// <param name="datasetList"></param>
        /// <returns></returns>
        public static List<BWDataset> CopyDatasetList(List<BWDataset> datasetList)
        {
            if (datasetList == null) return null;

            List<BWDataset> datasetListCopy = new List<BWDataset>();
            foreach (BWDataset dataset in datasetList)
            {
                if (dataset == null) continue;

                BWDataset datasetCopy = new BWDataset(dataset);
                datasetListCopy.Add(datasetCopy);
            }

            return datasetListCopy;
        }

        /// <summary>
        /// Assume srcList and dstList contains same datasets but having different data.
        /// This function won't change dstList and any datasets in dstList, but only changes the data
        /// of the datasets in dstList
        /// </summary>
        /// <param name="srcList"></param>
        /// <param name="dstList"></param>
        public static void CopyDatasetList2(List<BWDataset> srcList, List<BWDataset> dstList)
        {
            if (srcList == null || dstList == null || srcList.Count != dstList.Count) return;

            for (int k = 0; k < dstList.Count; k++)
            {
                if (srcList[k] == null || dstList[k] == null) continue;

                double[] data = null;
                int totalRecords = 0;
                srcList[k].GetData(out totalRecords, out data);
                dstList[k].SetData(totalRecords, data);
            }
        }

        private bool validateInput()
        {
            // datasets selected
            if (checkedListBoxDatasets.SelectedIndices == null || checkedListBoxDatasets.SelectedIndices.Count == 0)
            {
                //MessageBox.Show("Please select datasets to process!");
                String msg = MyStrings.String_Please_select_datasets_to_process;
                MessageBox.Show(msg);
                return false;
            }

            // algorithm selected
            if (radioButtonMedian.Checked == false && radioButtonMedianFilter.Checked == false)
            {
                //MessageBox.Show("Please select an algorithm!");
                String msg = MyStrings.String_Please_select_an_algorithm;
                MessageBox.Show(msg);
                return false;
            }

            // cutoff selected
            if (comboBoxCutOff.SelectedIndex == -1)
            {
                //MessageBox.Show("Please select a cutoff value!");
                String msg = MyStrings.String_Please_select_a_cutoff_value;
                MessageBox.Show(msg);
                return false;
            }

            // start and end depth
            if (algorithm == BWEnumAlgorithm.Median)
            {
                if (BWUtility.ValidateFloatingNumberTextControl("Start depth", textBoxStartDepth.Text, BWTextFormat.NonNegativeFloatingNumber, 0, 1000000) == false ||
                    BWUtility.ValidateFloatingNumberTextControl("End depth", textBoxEndDepth.Text, BWTextFormat.NonNegativeFloatingNumber, 0, 10000000) == false)
                {
                    return false;
                }

                double start = double.Parse(textBoxStartDepth.Text);
                double end = double.Parse(textBoxEndDepth.Text);
                if (start >= end)
                {
                    //MessageBox.Show("Start depth should be less than end depth!");
                    //String msg = ResourceManager.GetString("String_Start_depth_should_be_less_than_end_depth");
                    String msg = MyStrings.String_Start_depth_should_be_less_than_end_depth;
                    MessageBox.Show(msg);
                    return false;
                }

                // step selected
                if (comboBoxStep.SelectedIndex == -1)
                {
                    //MessageBox.Show("Please select a step!");
                    //String msg = ResourceManager.GetString("String_Please_select_a_step");
                    String msg = MyStrings.String_Please_select_a_step;
                    MessageBox.Show(msg);
                    return false;
                }
            }

            // window size selected
            if (algorithm == BWEnumAlgorithm.MedianFilter)
            {
                if (comboBoxWindowSize.SelectedIndex == -1)
                {
                    String msg = MyStrings.String_Please_select_a_window_size;
                    MessageBox.Show(msg);
                    return false;
                }
            }

            return true;
        }

        private void processDataset(BWDataset dataset, int algorithm, double cutoff, double start, double end, double step, int window)
        {
            if (dataset == null || dataset.TotalRecords == 0) return;

            if (algorithm == 0)
            {   // Median
                // loop through depth
                int lastIndex = 0;  // avoid repeat
                List<BWDataPoint> dpList = new List<BWDataPoint>();

                for (double depth = start; depth < end; depth += step)
                {
                    double value = BWDataset.NO_READING;
                    List<double> valueList = new List<double>();
                    // collect all data
                    for (int i = lastIndex; i < dataset.TotalRecords; i++)
                    {
                        if (dataset[i, 0] < depth - step) continue;
                        //else if (dataset[i, 0] > depth) lastIndex = i;
                        else if (dataset[i, 0] > depth + step)
                        {
                            lastIndex = i;
                            break;
                        }
                        else
                        {
                            if (dataset.TotalColumns >= 4)
                            {   // 3rd column = OnBottom, 4th column = IsBad
                                bool onBottom = (Math.Abs(dataset[i, 2] - 1) < 1.0e-6) ? true : false;
                                bool isBad = (Math.Abs(dataset[i, 3] - 1) < 1.0e-6) ? true : false;

                                if (onBottom == false || isBad == true) continue;
                            }

                            if (BWDataset.IsNoReading(dataset[i, 1]) == false) valueList.Add(dataset[i, 1]);
                        }
                    }

                    if (valueList.Count == 0) value = BWDataset.NO_READING;
                    else
                    {
                        value = doAlgorithm(valueList, algorithm, cutoff);
                    }

                    if (BWDataset.IsNoReading(value) == false)
                    {
                        BWDataPoint dp = new BWDataPoint(depth, value);
                        if (dataset.TotalColumns >= 4)
                        {
                            dp = new BWDataPoint(new double[] { depth, value, 1, 0 });
                        }
                        dpList.Add(dp);
                    }
                }

                dataset.SetData(dpList);

                // interpolate missing data
                if (checkBoxInterpolate.Checked == true) interpolateMissingData(dataset, start, end, step);
            }
            else
            {   // Median Filter
                // loop through value
                List<BWDataPoint> dpList = new List<BWDataPoint>();

                for (int i = 0; i < dataset.TotalRecords; i++)
                {
                    double value = BWDataset.NO_READING;
                    List<double> valueList = new List<double>();
                    // collect all data in window
                    for (int j = i - window / 2; j <= i + window / 2; j++)
                    {
                        int index = j;
                        if (j < 0) index = 0;
                        else if (j >= dataset.TotalRecords) index = dataset.TotalRecords - 1;
                        else
                        {
                            index = j;
                        }

                        if (dataset.TotalColumns >= 4)
                        {   // 3rd column = OnBottom, 4th column = IsBad
                            bool onBottom = (Math.Abs(dataset[index, 2] - 1) < 1.0e-6) ? true : false;
                            bool isBad = (Math.Abs(dataset[index, 3] - 1) < 1.0e-6) ? true : false;

                            if (onBottom == false || isBad == true) continue;
                        }

                        if (BWDataset.IsNoReading(dataset[index, 1]) == false) valueList.Add(dataset[index, 1]);
                    }

                    if (valueList.Count == 0) value = BWDataset.NO_READING;
                    else
                    {
                        value = doAlgorithm(valueList, algorithm, cutoff);
                    }

                    if (BWDataset.IsNoReading(value) == false)
                    {
                        BWDataPoint dp = new BWDataPoint(dataset[i, 0], value);
                        if (dataset.TotalColumns >= 4)
                        {
                            dp = new BWDataPoint(new double[] { dataset[i, 0], value, 1, 0 });
                        }

                        dpList.Add(dp);
                    }
                }

                dataset.SetData(dpList);
            }
        }

        private double doAlgorithm(List<double> valueList, int algorithm, double cutoff)
        {
            if (valueList == null || valueList.Count == 0) return BWDataset.NO_READING;

            double value = BWDataset.NO_READING;

            double sum = 0;
            double count = 0;

            valueList.Sort();
            int n = valueList.Count;

            if (n == 1) value = valueList[0];
            else if (n == 2) value = (valueList[0] + valueList[1]) / 2;
            else
            {
                for (int k = 0; k < valueList.Count; k++)
                {
                    if (k < (n - 1) * cutoff) continue;
                    else if (k > (n - 1) * (1 - cutoff)) continue;
                    else
                    {
                        sum += valueList[k];
                        count++;
                    }
                }

                if (count > 0) value = sum / count;
                else value = BWDataset.NO_READING;
            }

            return value;
        }

        private void interpolateMissingData(BWDataset dataset, double start, double end, double step)
        {
            if (dataset == null) return;

            int totalRecords = 0;
            double[] data = null;
            dataset.GetData(out totalRecords, out data);
            if (totalRecords == 0 || data == null) return;

            int totalColumns = dataset.TotalColumns;
            int valueCol = 1;   // assume depth column index = 0, value column index = 1

            List<BWDataPoint> dpList = new List<BWDataPoint>();

            int rowIndex = 0;
            for (double depth = start; depth < end; depth += step)
            {
                double value = BWDataset.NO_READING;

                double depthStart = data[totalColumns * 0 + 0];
                double depthEnd = data[totalColumns * (totalRecords - 1) + 0];

                if (depth < depthStart) value = data[totalColumns * 0 + valueCol];
                else if (depth > depthEnd) value = data[totalColumns * (totalRecords - 1) + valueCol];
                else
                {   // check depth to see if it's in dataset
                    double depthExist = data[totalColumns * rowIndex + 0];
                    double valueExist = data[totalColumns * rowIndex + valueCol];
                    if (Math.Abs(depth - depthExist) < 1.0e-6)
                    {   // depth in dataset
                        value = valueExist;
                        rowIndex++;
                    }
                    else
                    {   // depth not in dataset
                        int lastIndex = -1;
                        BWDatasetUtility.BinarySearch(data, totalColumns, totalRecords, 0, valueCol, depth, false, out value, ref lastIndex);
                    }
                }

                BWDataPoint dp = new BWDataPoint(depth, value);
                if (dataset.TotalColumns >= 4)
                {
                    dp = new BWDataPoint(new double[] { depth, value, 1, 0 });
                }
                dpList.Add(dp);
            }

            dataset.SetData(dpList);
        }
    }
}
