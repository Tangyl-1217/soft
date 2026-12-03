using System;
using System.Collections.Generic;
using System.Text;
using System.IO.Ports;
using System.Windows.Forms;     // for message box
using System.Threading;

using BWNSUtility;
using neoCSNet2003;             // for value can

///
///     Number  Date        Developer   Update
///     1       2/21/2013   SW          Add special handle in BWToolsSerialPort::Send() for data.length if a multiple of 64
///     2       2/26/2014   SW          Add Dispose() method in serial port class to stop receiving thread as the program exits unexpectly
///     3       9/8/2014    SW          Rename BWSerialPort to BWToolsSerialPort, create new class BWSerialPort as base class
///

namespace BWNSProtocol
{
    public enum BWEnumCommunication
    {
        Any = -1,
        RS232 = 0,
        CAN = 2,
    }

    public abstract class BWCommunicationObject
    {
        public abstract bool Open();
        public abstract void Send(byte[] data);
        public abstract byte[] Receive();
        public abstract void Close();
        public abstract String GetLastError();
        public abstract void Dispose();
    }

    public class BWSerialPort : BWCommunicationObject
    {
        protected SerialPort serialPort;
        protected String errorMsg = String.Empty;

        // receiving data buffer
        protected static int maxNumOfDataReceived = 1024 * 100;
        protected static int minPacketLength = 8;
        protected static int maxPacketLength = 1024;
        protected int numOfDataReceived = 0;
        protected int numOfDataProcessed = 0;
        protected byte[] dataReceived = new byte[maxNumOfDataReceived];

        private BWCommunicationHelper helper;

        public BWSerialPort(SerialPort serialPortIn)
        {
            serialPort = serialPortIn;

            helper = new BWCommunicationHelper(this);
        }

        public override void Dispose()
        {
            if (serialPort != null)
            {
                serialPort.Dispose();
                serialPort = null;
            }

            if (helper != null)
            {
                helper.Dispose();
                helper = null;
            }
        }

        public override bool Open()
        {
            if (serialPort == null) return false;
            if (serialPort.IsOpen == false)
            {
                try
                {
                    serialPort.Open();
                    errorMsg = "Serial port opens successfully!";

                    // start receiving
                    Thread receivingDataThread = new Thread(new ThreadStart(autoReceive));
                    receivingDataThread.IsBackground = true;
                    receivingDataThread.Start();

                    // watch if communication is interrupted
                    helper.StartWatcher();

                    return true;
                }
                catch (Exception ex)
                {
                    errorMsg = "Serial port can't be opened: " + ex.Message;
                    return false;
                }
            }

            return true;
        }
        public override void Send(byte[] data)
        {
            try
            {
                if (data == null || data.Length == 0) return;

                if (serialPort.IsOpen == false) serialPort.Open();

                serialPort.Write(data, 0, data.Length);
            }
            catch (Exception ex)
            {
                errorMsg = "Problem in sending: " + ex.Message;
            }
        }
        // need override
        public override byte[] Receive()
        {
            return null;
        }
        public override void Close()
        {
            if (serialPort == null || serialPort.IsOpen == false) return;
            serialPort.Close();

            // stop watcher
            if (helper != null)
            {
                helper.StopWatcher();
            }
        }

        public override String GetLastError()
        {
            String lastError = errorMsg;
            errorMsg = String.Empty;
            return lastError;
        }

        protected void autoReceive()
        {
            if (serialPort == null) return;

            while (serialPort != null && serialPort.IsOpen == true)
            {
                try
                {
                    int length = serialPort.BytesToRead;
                    if (length == 0) continue;

                    byte[] data = new byte[length];
                    serialPort.Read(data, 0, length);
                    if (data == null || data.Length == 0) continue;

                    int n = data.Length;
                    if (numOfDataReceived + n < maxNumOfDataReceived)
                    {
                        Array.Copy(data, 0, dataReceived, numOfDataReceived, n);
                        numOfDataReceived += n;
                    }
                    else
                    {
                        int p = numOfDataReceived + n - maxNumOfDataReceived;
                        Array.Copy(data, 0, dataReceived, numOfDataReceived, (n - p));
                        Array.Copy(data, (n - p), dataReceived, 0, p);
                        numOfDataReceived = p;
                    }
                }
                catch (InvalidOperationException ex)
                {
                    String msg = String.Format("Error: BWSerialPort::autoReceive(): ");
                    BWUtility.DebugLog(msg + ex.Message);
                    errorMsg = ex.Message;

                    if (helper != null)
                    {   // try to re-open the port
                        helper.HandlePortClosedAccidently();
                    }
                    break;
                }
            }
        }
    }

    public class BWValueCan : BWCommunicationObject
    {
        protected int m_hObject;        // handle for device
        protected bool m_bPortOpen;	    // tells the port status of the device

        protected String errorMsg = String.Empty;

        // The tool current connect to
        // Default: 0x01
        // MWD: 0x02
        // RES: 0x03
        // GAM: 0x04
        public BWEnumToolAddress CurrentToolAddress = BWEnumToolAddress.Surface;

        public BWValueCan()
        {
            errorMsg = String.Empty;
        }

        public override void Dispose()
        {   // do nothing
        }

        public override bool Open()
        {
            // check if the port is already open
            if (m_bPortOpen == true)
            {
                errorMsg = "Can is already open";
                return true;
            }

            byte[] bNetwork = new byte[64];             // List of hardware IDs
            // File NetworkID array
            for (int k = 0; k < 64; k++)
            {
                bNetwork[k] = Convert.ToByte(k);
            }

            // Set the number of devices to find
            int numDevices = 1;
            NeoDevice ndNeoToOpen = new NeoDevice(); 	// Struct holding detected hardware information
            int iResult;

            // Search for connected hardware
            iResult = icsNeoDll.icsneoFindNeoDevices(65535, ref ndNeoToOpen, ref numDevices);

            if (iResult == 0)
            {
                errorMsg = "Problem finding devices";
                return false;
            }

            if (numDevices < 1)
            {
                errorMsg = "No devices found";
                return false;
            }

            // Open the first found device
            iResult = icsNeoDll.icsneoOpenNeoDevice(ref ndNeoToOpen, ref m_hObject, ref bNetwork[0], 1, 0);
            if (iResult == 1)
            {
                errorMsg = "Port Opened OK!";
            }
            else
            {
                errorMsg = "Problem Opening Port";
                return false;
            }

            // Set device open flag
            m_bPortOpen = true;
            setBitRate();

            return true;
        }
        public override void Send(byte[] data)
        {
            if (data == null || data.Length == 0) return;

            // Has the user open neoVI yet?;
            if (m_bPortOpen == false)
            {
                errorMsg = "ValueCAN is not opened";
                return; // do not send messages if we haven't opened neoVI yet
            }

            BWDataPacket dataPacket = new BWDataPacket(data);
            BWDataFrame dataFrame = new BWDataFrame();

            int length = data.Length;
            if (length <= 8)
            {   // single frame
                sendDataFrame(data, dataPacket.DstAddr, dataPacket.SrcAddr, BWDataFrame.BWEnumFramePosition.Single);
            }
            else
            {
                for (int pos = 0; pos < length; pos += 8)
                {
                    int actualLength = 8;
                    BWDataFrame.BWEnumFramePosition framePos = BWDataFrame.BWEnumFramePosition.Middle;
                    if (pos == 0) framePos = BWDataFrame.BWEnumFramePosition.Start;
                    else if (pos + 8 >= length)
                    {
                        framePos = BWDataFrame.BWEnumFramePosition.End;
                        actualLength = length - pos;
                    }
                    else framePos = BWDataFrame.BWEnumFramePosition.Middle;

                    System.Diagnostics.Debug.Assert(actualLength > 0 && actualLength <= 8);
                    if (actualLength == 0 || actualLength > 8)
                    {
                        errorMsg = "Problem in sending data";
                        return;
                    }
                    byte[] frameData = new byte[actualLength];
                    Array.Copy(data, pos, frameData, 0, actualLength);
                    sendDataFrame(frameData, dataPacket.DstAddr, dataPacket.SrcAddr, framePos);
                }
            }
        }
        // need override
        public override byte[] Receive()
        {
            return null;
        }
        public override void Close()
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

        public override String GetLastError()
        {
            String lastError = errorMsg;
            errorMsg = String.Empty;
            return lastError;
        }

        // bitRate = 250K for Tools, need override by SurfaceCan
        protected virtual void setBitRate()
        {
            int iBitRateToUse;
            int iNetworkID;
            int iResult;

            if (m_bPortOpen == false)
            {
                errorMsg = "ValueCan is not opened";
                return;  // do not read messages if we haven't opened neoVI yet
            }

            iNetworkID = Convert.ToInt32(eNETWORK_ID.NETID_HSCAN);

            iBitRateToUse = 250000;
            //iBitRateToUse = 100000;

            //Set the bit rate
            iResult = icsNeoDll.icsneoSetBitRate(m_hObject, iBitRateToUse, iNetworkID);
            if (iResult == 0)
            {
                errorMsg = "Problem setting bit rate";
            }
            else
            {
                errorMsg = "Bit rate set" + " " + iBitRateToUse.ToString(); ;
            }
        }

        protected void sendDataFrame(byte[] frameData, byte dstAddr, byte srcAddr, BWDataFrame.BWEnumFramePosition framePos)
        {
            if (frameData == null || frameData.Length == 0 || frameData.Length > 8) return;

            long lResult;
            icsSpyMessage stMessagesTx = new icsSpyMessage();

            // load the message structure
            stMessagesTx.NetworkID = Convert.ToByte(eNETWORK_ID.NETID_HSCAN);
            stMessagesTx.StatusBitField = 0;            // Not Extended
            stMessagesTx.NumberBytesHeader = 11;
            stMessagesTx.ArbIDOrHeader = 1;           // The ArbID = 101 in hex string

            int length = frameData.Length;
            BWDataFrame dataFrame = new BWDataFrame();
            dataFrame.Priority = BWDataFrame.BWEnumPriority.High;
            // be careful: these two address are different, but this assignment still works
            // dataFrame.DstAddr: only lowerest 3 bits is effective
            // dataPacket.DstAddr: 1 byte, highest 5 bits is tool address, lowest 3 bits is board address
            // here we want to assign the lowest 3 bits (board address) to dataFrame.DstAddr

            //dataFrame.DstAddr = dstAddr;
            BWToolBoardAddress toolBoardAddress = new BWToolBoardAddress(dstAddr);
            if (CurrentToolAddress == BWEnumToolAddress.Surface || toolBoardAddress.ToolAddress == CurrentToolAddress)
            {
                dataFrame.DstAddr = dstAddr;
            }
            else
            {   // if not in the same sub network, send to FSK
                dataFrame.DstAddr = 0x07;
            }
            dataFrame.SrcAddr = srcAddr;
            dataFrame.FramePos = framePos;
            dataFrame.M30 = 0;
            stMessagesTx.ArbIDOrHeader = dataFrame.ToInt();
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
            }
        }
    }

    public class BWToolsSerialPort : BWSerialPort
    {
        public BWToolsSerialPort(SerialPort serialPortIn)
            : base(serialPortIn)
        {
        }

        // handle multiple of 64 bytes
        public override void Send(byte[] data)
        {
            try
            {
                if (data == null || data.Length == 0) return;

                // avoid data length is a multiple of 64, which cause usb not response
                if (data.Length % 64 == 0)
                {
                    byte[] temp = new byte[data.Length + 1];
                    Array.Copy(data, temp, data.Length);
                    data = temp;
                }

                if (serialPort.IsOpen == false) serialPort.Open();

                serialPort.Write(data, 0, data.Length);
            }
            catch (Exception ex)
            {
                errorMsg = "Problem in sending: " + ex.Message;
            }
        }

        public override byte[] Receive()
        {
            int curPos = numOfDataReceived;

            if (numOfDataProcessed == curPos) return null;

            // get received data
            int length = 0;
            byte[] data = null;
            if (numOfDataProcessed < curPos)
            {
                length = curPos - numOfDataProcessed;
                data = new byte[length];
                Array.Copy(dataReceived, numOfDataProcessed, data, 0, length);
            }
            else
            {
                int length1 = maxNumOfDataReceived - numOfDataProcessed;
                length = curPos + length1;
                data = new byte[length];
                Array.Copy(dataReceived, numOfDataProcessed, data, 0, length1);
                Array.Copy(dataReceived, 0, data, length1, curPos);
            }

            // process received data
            byte[] multiPacketBytes = null;
            int pos = 0;
            while (true)
            {
                byte[] singlePacket = processReceivedDataByte(data, ref pos);
                if (singlePacket == null) break;

                if (multiPacketBytes == null)
                {
                    multiPacketBytes = new byte[singlePacket.Length];
                    Array.Copy(singlePacket, 0, multiPacketBytes, 0, singlePacket.Length);
                }
                else
                {
                    byte[] temp = new byte[multiPacketBytes.Length];
                    Array.Copy(multiPacketBytes, temp, multiPacketBytes.Length);
                    multiPacketBytes = new byte[multiPacketBytes.Length + 3 + singlePacket.Length];
                    Array.Copy(temp, 0, multiPacketBytes, 0, temp.Length);
                    byte[] separator = { 0x58, 0x58, 0x58 };    // XXX
                    Array.Copy(separator, 0, multiPacketBytes, temp.Length, 3);
                    Array.Copy(singlePacket, 0, multiPacketBytes, temp.Length + 3, singlePacket.Length);
                }
            }

            numOfDataProcessed += pos;
            numOfDataProcessed = numOfDataProcessed % maxNumOfDataReceived;

            return multiPacketBytes;
        }

        /// <summary>
        /// returns a whole packet
        /// </summary>
        /// <param name="data"></param>
        /// <param name="pos"></param>
        /// <returns>whole packet</returns>
        protected virtual byte[] processReceivedDataByte(byte[] data, ref int pos)
        {
            if (data == null || data.Length == 0 || pos >= data.Length) return null;

            // temperary add for debugging
            String msgT1 = String.Format("data: {0}, pos: {1}", BWConverter.BytesToHexString(data), pos);
            String debugMsgT1 = "BWSerialPort::processReceivedDataByte(): " + msgT1;
            BWUtility.DebugLog(debugMsgT1);
            //System.Diagnostics.Debug.WriteLine(msgT1);

            // skip bytes of 0xAA, here assumes the starting byte of a data packet != 0xAA
            while (pos < data.Length && data[pos] == 0xAA) pos++;
            if (pos + minPacketLength > data.Length)
            {   // if received data length < minimum data packet length, return nothing
                return null;
            }

            int packetLength = 256 * data[pos + 3] + data[pos + 2];

            if (packetLength == 0 || packetLength > maxPacketLength)
            {   // wrong packetLength, skip current packet
                errorMsg = BWConverter.BytesToHexString(data);
                errorMsg += ", Pos = " + pos.ToString();

                String debugMsg = "BWSerialPort::processReceivedDataByte(): " + errorMsg;
                BWUtility.DebugLog(debugMsg);

                while (pos < data.Length - 3 &&
                    (data[pos] != 0xAA || data[pos + 1] != 0xAA || data[pos + 2] != 0xAA)) pos++;

                return processReceivedDataByte(data, ref pos);
            }

            if (pos + packetLength > data.Length)
            {   // if received data length < data packet length, return nothing
                String s = BWConverter.BytesToHexString(data);
                return null;
            }

            byte[] packetData = new byte[packetLength];
            Array.Copy(data, pos, packetData, 0, packetLength);
            pos += packetLength;

            // temperary add for debugging
            String msgT = String.Format("returned packetData: {0}, pos: {1}", BWConverter.BytesToHexString(packetData), pos);
            String debugMsgT = "BWSerialPort::processReceivedDataByte(): " + msgT;
            BWUtility.DebugLog(debugMsgT);

            return packetData;
        }
    }

    public class BWToolsValueCan : BWValueCan
    {
        private byte[][] dataPacketArray;
        private int[] dataPacketPos;
        private const int numberOfBoardAddress = 8;
        private const int numberOfDataPacketBytes = 65536;

        public BWToolsValueCan()
            : base()
        {
            dataPacketPos = new int[numberOfBoardAddress];
            dataPacketArray = new byte[numberOfBoardAddress][];
            for (int i = 0; i < numberOfBoardAddress; i++)
            {
                dataPacketPos[i] = 0;
                dataPacketArray[i] = new byte[numberOfDataPacketBytes];
            }

            errorMsg = String.Empty;
        }

        public override byte[] Receive()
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
            icsSpyMessage[] stMessages = new icsSpyMessage[20000];   //TempSpace for messages
            int rc = icsNeoDll.icsneoGetMessages(m_hObject, ref stMessages[0], ref numMsgs, ref numErrs);
            // was the read successful?
            if (rc != 1)
            {
                errorMsg = "Problem Reading Messages";
                //MessageBox.Show(errorMsg);
                return null;
            }

            byte[] dataPacketsToReturn = null;
            byte[] dataPacketsSeperator = { 0x58, 0x58, 0x58 };     // XXX
            for (int k = 0; k < numMsgs; k++)
            {
                //Get the byte count
                int NBytes = stMessages[k].NumberBytesData;
                if (NBytes == 0) continue;

                // Was it a CAN or other protocol
                if (Convert.ToBoolean(stMessages[k].Protocol == Convert.ToInt32(ePROTOCOL.SPY_PROTOCOL_CAN)))
                {
                    // list the arb id
                    int frameHeader = stMessages[k].ArbIDOrHeader;
                    BWDataFrame dataFrame = new BWDataFrame(frameHeader);
                    int srcAddr = dataFrame.SrcAddr;
                    System.Diagnostics.Debug.Assert(srcAddr >= 0 && srcAddr < numberOfBoardAddress);
                    if (srcAddr < 0 || srcAddr >= numberOfBoardAddress)
                    {
                        errorMsg = "Problem in receiveing data";
                        //MessageBox.Show(errorMsg);
                        return null;
                    }

                    byte[] dataReceived = new byte[NBytes];
                    if (NBytes >= 1) dataReceived[0] = stMessages[k].Data1;
                    if (NBytes >= 2) dataReceived[1] = stMessages[k].Data2;
                    if (NBytes >= 3) dataReceived[2] = stMessages[k].Data3;
                    if (NBytes >= 4) dataReceived[3] = stMessages[k].Data4;
                    if (NBytes >= 5) dataReceived[4] = stMessages[k].Data5;
                    if (NBytes >= 6) dataReceived[5] = stMessages[k].Data6;
                    if (NBytes >= 7) dataReceived[6] = stMessages[k].Data7;
                    if (NBytes >= 8) dataReceived[7] = stMessages[k].Data8;

                    switch (dataFrame.FramePos)
                    {
                        case BWDataFrame.BWEnumFramePosition.Single:
                            if (dataPacketsToReturn == null)
                            {
                                dataPacketsToReturn = new byte[NBytes];
                                Array.Copy(dataReceived, dataPacketsToReturn, NBytes);
                            }
                            else
                            {
                                //dataPacketsToReturn += dataPacketsSeperator + hexString;
                                byte[] temp = dataPacketsToReturn;
                                dataPacketsToReturn = new byte[temp.Length + 3 + NBytes];
                                Array.Copy(temp, 0, dataPacketsToReturn, 0, temp.Length);
                                Array.Copy(dataPacketsSeperator, 0, dataPacketsToReturn, temp.Length, 3);
                                Array.Copy(dataReceived, 0, dataPacketsToReturn, temp.Length + 3, NBytes);
                            }
                            dataPacketPos[srcAddr] = 0;
                            break;
                        case BWDataFrame.BWEnumFramePosition.Start:
                            // in general, dataPacketPos[dst?Addr] not must be 0, since there may be 
                            // previous data left over which didn't get ending stream
                            //System.Diagnostics.Debug.Assert(dataPacketPos[dst?Addr] == 0);
                            dataPacketPos[srcAddr] = 0;
                            Array.Copy(dataReceived, 0, dataPacketArray[srcAddr], dataPacketPos[srcAddr], NBytes);
                            dataPacketPos[srcAddr] += NBytes;
                            break;
                        case BWDataFrame.BWEnumFramePosition.Middle:
                            System.Diagnostics.Debug.Assert(dataPacketPos[srcAddr] + NBytes < numberOfDataPacketBytes);
                            Array.Copy(dataReceived, 0, dataPacketArray[srcAddr], dataPacketPos[srcAddr], NBytes);
                            dataPacketPos[srcAddr] += NBytes;
                            break;
                        case BWDataFrame.BWEnumFramePosition.End:
                            System.Diagnostics.Debug.Assert(dataPacketPos[srcAddr] + NBytes < numberOfDataPacketBytes);
                            Array.Copy(dataReceived, 0, dataPacketArray[srcAddr], dataPacketPos[srcAddr], NBytes);
                            int dataLength = dataPacketPos[srcAddr] + NBytes;
                            byte[] dataPacketBytes = new byte[dataLength];
                            Array.Copy(dataPacketArray[srcAddr], 0, dataPacketBytes, 0, dataLength);
                            //hexString = BWNSUtility.BWConverter.BytesToHexString(dataPacketBytes);
                            if (dataPacketsToReturn == null)
                            {
                                dataPacketsToReturn = new byte[dataLength];
                                Array.Copy(dataPacketBytes, dataPacketsToReturn, dataLength);
                            }
                            else
                            {
                                //dataPacketsToReturn += dataPacketsSeperator + hexString;
                                byte[] temp = dataPacketsToReturn;
                                dataPacketsToReturn = new byte[temp.Length + 3 + dataLength];
                                Array.Copy(temp, 0, dataPacketsToReturn, 0, temp.Length);
                                Array.Copy(dataPacketsSeperator, 0, dataPacketsToReturn, temp.Length, 3);
                                Array.Copy(dataPacketBytes, 0, dataPacketsToReturn, temp.Length + 3, dataLength);
                            }
                            dataPacketPos[srcAddr] = 0;
                            break;
                        default:
                            break;
                    }
                }
            }

            return dataPacketsToReturn;
        }

        // bitRate = 250K
        protected override void setBitRate()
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
            //iBitRateToUse = 100000;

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
    }
}
