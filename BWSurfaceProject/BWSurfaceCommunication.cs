using System;
using System.Collections.Generic;
using System.Text;
using neoCSNet2003;             // for value can

namespace BWNSProject
{
    public class BWValueCan
    {
        private int m_hObject;		 //handle for device
        private bool m_bPortOpen;	 //tells the port status of the device

        //private byte[][] dataPacketArray;
        //private int[] dataPacketPos;
        //private const int numberOfBoardAddress = 8;
        //private const int numberOfDataPacketBytes = 255;

        private const int packetSize = 8;       // each message has 8 bytes, special for Bitswave DAQ
        private icsSpyMessage[] stMessages = new icsSpyMessage[2000];   //TempSpace for messages

        private String errorMsg = String.Empty;

        public BWValueCan()
        {
            //dataPacketPos = new int[numberOfBoardAddress];
            //dataPacketArray = new byte[numberOfBoardAddress][];
            //for (int i = 0; i < numberOfBoardAddress; i++)
            //{
            //    dataPacketPos[i] = 0;
            //    dataPacketArray[i] = new byte[numberOfDataPacketBytes];
            //}
            errorMsg = String.Empty;
        }

        public bool Open()
        {
            //check if the port is already open
            if (m_bPortOpen == true) return true;

            byte[] bNetwork = new byte[64];             //List of hardware IDs
            //File NetworkID array
            for (int k = 0; k < 64; k++)
            {
                bNetwork[k] = Convert.ToByte(k);
            }

            //Set the number of devices to find
            int numDevices = 1;
            NeoDevice ndNeoToOpen = new NeoDevice(); 	//Struct holding detected hardware information
            ndNeoToOpen.MaxAllowedClients = 2;

            int iResult;

            //Search for connected hardware
            iResult = icsNeoDll.icsneoFindNeoDevices(65535, ref ndNeoToOpen, ref numDevices);

            if (iResult == 0)
            {
                errorMsg = "Problem finding devices";
                //MessageBox.Show(errorMsg);
                return false;
            }

            if (numDevices < 1)
            {
                errorMsg = "No devices found";
                //MessageBox.Show(errorMsg);
                return false;
            }

            //Open the first found device
            iResult = icsNeoDll.icsneoOpenNeoDevice(ref ndNeoToOpen, ref m_hObject, ref bNetwork[0], 1, 0);
            if (iResult == 1)
            {
                errorMsg = "Port Opened OK!";
                //MessageBox.Show(errorMsg);
            }
            else
            {
                errorMsg = "Problem Opening Port";
                //MessageBox.Show(errorMsg);
                return false;
            }

            //Set device open flag
            m_bPortOpen = true;
            setBitRate();

            return true;
        }

        /// <summary>
        /// send 8 bytes
        /// </summary>
        /// <param name="data"></param>
        public void Send(byte[] data)
        {
            if (data == null || data.Length == 0) return;
            System.Diagnostics.Debug.Assert(data.Length == 8);

            // Has the user open neoVI yet?;
            if (m_bPortOpen == false)
            {
                errorMsg = "ValueCAN is not opened";
                //MessageBox.Show(errorMsg);
                return; // do not send messages if we haven't opened neoVI yet
            }

            int length = data.Length;
            if (length <= 8)
            {   // single frame
                sendDataFrame(data);
            }
        }
        /// <summary>
        /// possibly returns multiple data packets, seperated by "XXX"
        /// </summary>
        /// <returns></returns>
        public byte[] Receive()
        {
            if (m_bPortOpen == false)
            {
                errorMsg = "ValueCAN is not opened";
                //MessageBox.Show(errorMsg);
                return null;  // do not read messages if we haven't opened neoVI yet
            }

            // read the messages from the driver
            int numMsgs = 0;
            int numErrs = 0;
            //icsSpyMessage[] stMessages = new icsSpyMessage[2000];   //TempSpace for messages
            int rc = icsNeoDll.icsneoGetMessages(m_hObject, ref stMessages[0], ref numMsgs, ref numErrs);
            // was the read successful?
            if (rc != 1)
            {
                errorMsg = "Problem Reading Messages";
                //MessageBox.Show(errorMsg);
                return null;
            }

            if (numMsgs == 0) return null;

            byte[] temp = new byte[numMsgs * packetSize];
            int count = 0;
            for (int k = 0; k < numMsgs; k++)
            {
                //Get the byte count
                int NBytes = stMessages[k].NumberBytesData;
                if (NBytes == 0 || NBytes != packetSize) continue;

                // Was it a CAN or other protocol
                if (Convert.ToBoolean(stMessages[k].Protocol == Convert.ToInt32(ePROTOCOL.SPY_PROTOCOL_CAN)))
                {
                    // list the arb id
                    int frameHeader = stMessages[k].ArbIDOrHeader;

                    byte[] dataReceived = new byte[NBytes];
                    if (NBytes >= 1) dataReceived[0] = stMessages[k].Data1;
                    if (NBytes >= 2) dataReceived[1] = stMessages[k].Data2;
                    if (NBytes >= 3) dataReceived[2] = stMessages[k].Data3;
                    if (NBytes >= 4) dataReceived[3] = stMessages[k].Data4;
                    if (NBytes >= 5) dataReceived[4] = stMessages[k].Data5;
                    if (NBytes >= 6) dataReceived[5] = stMessages[k].Data6;
                    if (NBytes >= 7) dataReceived[6] = stMessages[k].Data7;
                    if (NBytes >= 8) dataReceived[7] = stMessages[k].Data8;

                    Array.Copy(dataReceived, 0, temp, count * packetSize, packetSize);
                    count++;
                }
            }

            if (count == 0) return null;

            byte[] data = new byte[count * packetSize];
            Array.Copy(temp, data, count * packetSize);

            return data;
        }
        public void Close()
        {
            int iResult;
            int numErrors = 0;

            //close the port
            iResult = icsNeoDll.icsneoClosePort(m_hObject, ref numErrors);
            if (iResult == 1)
            {
                errorMsg = "Port Closed OK!";
                //MessageBox.Show(errorMsg);
            }
            else
            {
                errorMsg = "Problem Closing Port";
                //MessageBox.Show(errorMsg);
            }

            //Clear device type and open flag
            m_bPortOpen = false;
        }
        public String GetLastError()
        {
            String lastError = errorMsg;
            //errorMsg = String.Empty;
            return lastError;
        }

        private void setBitRate()
        {
            int iBitRateToUse;
            int iNetworkID;
            int iResult;

            if (m_bPortOpen == false)
            {
                errorMsg = "ValueCan is not opened";
                //MessageBox.Show(errorMsg);
                return;  // do not read messages if we haven't opened neoVI yet
            }

            iNetworkID = Convert.ToInt32(eNETWORK_ID.NETID_HSCAN);

            iBitRateToUse = 250000;
            //iBitRateToUse = 1000000;

            //Set the bit rate
            iResult = icsNeoDll.icsneoSetBitRate(m_hObject, iBitRateToUse, iNetworkID);
            if (iResult == 0)
            {
                errorMsg = "Problem setting bit rate";
                //MessageBox.Show(errorMsg);
            }
            else
            {
                errorMsg = "Bit rate set" + " " + iBitRateToUse.ToString(); ;
                //MessageBox.Show(errorMsg);
            }
        }
        private void sendDataFrame(byte[] frameData)
        {
            if (frameData == null || frameData.Length == 0 || frameData.Length > 8) return;

            long lResult;
            icsSpyMessage stMessagesTx = new icsSpyMessage();

            // load the message structure
            stMessagesTx.NetworkID = Convert.ToByte(eNETWORK_ID.NETID_HSCAN);
            stMessagesTx.StatusBitField = 0;            // Not Extended
            stMessagesTx.NumberBytesHeader = 11;
            stMessagesTx.ArbIDOrHeader = 257;           // The ArbID = 101 in hex string

            int length = frameData.Length;
            stMessagesTx.NumberBytesData = (byte)(length);
            stMessagesTx.Data1 = frameData[0];
            stMessagesTx.Data2 = (length > 1) ? frameData[1] : Convert.ToByte(0);
            stMessagesTx.Data3 = (length > 2) ? frameData[2] : Convert.ToByte(0);
            stMessagesTx.Data4 = (length > 3) ? frameData[3] : Convert.ToByte(0);
            stMessagesTx.Data5 = (length > 4) ? frameData[4] : Convert.ToByte(0);
            stMessagesTx.Data6 = (length > 5) ? frameData[5] : Convert.ToByte(0);
            stMessagesTx.Data7 = (length > 6) ? frameData[6] : Convert.ToByte(0);
            stMessagesTx.Data8 = (length > 7) ? frameData[7] : Convert.ToByte(0);

            // Transmit the assembled message
            System.Threading.Thread.Sleep(1);
            lResult = icsNeoDll.icsneoTxMessages(m_hObject, ref stMessagesTx, (int)eNETWORK_ID.NETID_HSCAN, 0);
            // Test the returned result
            if (lResult != 1)
            {
                errorMsg = "Problem Transmitting Message";
                //MessageBox.Show(errorMsg);
            }
        }
    }
}
