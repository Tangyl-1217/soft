using System;
using System.Collections.Generic;
using System.Text;
using System.IO.Ports;
//using System.Windows.Forms;     // for message box
using System.Threading;

using neoCSNet2003;             // for value can
using BWNSProtocol;
using BWNSUtility;

///
///     Number  Date        Developer   Update
///     1       7/26/2013   SW          Update Receive() to receive data from new surface board through CAN, which uses packeted data
///     2       8/6/2013    SW          Update Send() to make BWSimulation works with new Receive() function
///

namespace BWNSProject
{
    public abstract class BWSurfaceCommunicationObject
    {
        public abstract bool Open();
        public abstract void Send(byte[] data);
        public abstract void Send2(byte[] data);
        public abstract byte[] Receive();
        public abstract void Close();
        public abstract String GetLastError();
    }

    public class BWSurfaceSerialPort : BWSurfaceCommunicationObject
    {
        private SerialPort serialPort;
        private String errorMsg = String.Empty;

        private const int packetSize = 8;       // each message has 8 bytes, special for Bitswave DAQ

        // receiving data buffer
        private static int maxNumOfDataReceived = 1024 * 100;
        private static int minPacketLength = 8;
        private static int maxPacketLength = 1024;
        private int numOfDataReceived = 0;
        private int numOfDataProcessed = 0;
        private byte[] dataReceived = new byte[maxNumOfDataReceived];

        public BWSurfaceSerialPort(SerialPort serialPortIn)
        {
            serialPort = serialPortIn;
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
                    receivingDataThread.Start();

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
                //MessageBox.Show(errorMsg);
            }
        }

        // same as Send()
        public override void Send2(byte[] data)
        {
            Send(data);
        }

        //public String Receive()
        //{
        //    int curPos = numOfDataReceived;

        //    if (numOfDataProcessed == curPos) return String.Empty;

        //    // get received data
        //    int length = 0;
        //    byte[] data = null;
        //    if (numOfDataProcessed < curPos)
        //    {
        //        length = curPos - numOfDataProcessed;
        //        data = new byte[length];
        //        Array.Copy(dataReceived, numOfDataProcessed, data, 0, length);
        //    }
        //    else
        //    {
        //        int length1 = maxNumOfDataReceived - numOfDataProcessed;
        //        length = curPos + length1;
        //        data = new byte[length];
        //        Array.Copy(dataReceived, numOfDataProcessed, data, 0, length1);
        //        Array.Copy(dataReceived, 0, data, length1, curPos);
        //    }

        //    // process received data
        //    String multiPacketString = String.Empty;
        //    int pos = 0;
        //    while (true)
        //    {
        //        String singlePacket = processReceivedData(data, ref pos);
        //        if (singlePacket == String.Empty) break;

        //        if (multiPacketString != String.Empty) multiPacketString += "XXX";
        //        multiPacketString += singlePacket;
        //    }

        //    numOfDataProcessed += pos;
        //    numOfDataProcessed = numOfDataProcessed % maxNumOfDataReceived;

        //    return multiPacketString;
        //}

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
                    multiPacketBytes = new byte[multiPacketBytes.Length + singlePacket.Length];
                    Array.Copy(temp, 0, multiPacketBytes, 0, temp.Length);
                    Array.Copy(singlePacket, 0, multiPacketBytes, temp.Length, singlePacket.Length);
                }
            }

            numOfDataProcessed += pos;
            numOfDataProcessed = numOfDataProcessed % maxNumOfDataReceived;

            //// for debugging
            //for (int i = 0; i < multiPacketBytes.Length; i++)
            //{
            //    System.Diagnostics.Debug.WriteLine(multiPacketBytes[i]);
            //}

            return multiPacketBytes;
        }

        public override void Close()
        {
            if (serialPort == null || serialPort.IsOpen == false) return;
            serialPort.Close();
        }

        public override String GetLastError()
        {
            String lastError = errorMsg;
            //errorMsg = String.Empty;
            return lastError;
        }

        private void autoReceive()
        {
            if (serialPort == null) return;

            while (serialPort.IsOpen == true)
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
        }
        // extract a single data packet from received data
        private String processReceivedData(byte[] data, ref int pos)
        {
            String hexString = String.Empty;
            if (data == null || data.Length == 0 || pos >= data.Length) return hexString;

            // skip bytes of 0xAA, here assumes the starting byte of a data packet != 0xAA
            while (pos < data.Length && data[pos] == 0xAA) pos++;
            if (pos + minPacketLength > data.Length)
            {   // if received data length < minimum data packet length, return nothing
                return String.Empty;
            }

            int packetLength = 256 * data[pos + 3] + data[pos + 2];

            if (packetLength > maxPacketLength)
            {   // wrong packetLength, skip current packet
                errorMsg = BWConverter.BytesToHexString(data);
                errorMsg += "Pos = " + pos.ToString();

                String debugMsg = "BWSerialPort::processReceivedData(): " + errorMsg;
                BWUtility.DebugLog(debugMsg);

                while (pos < data.Length - 3 &&
                    (data[pos] != 0xAA || data[pos + 1] != 0xAA || data[pos + 2] != 0xAA)) pos++;

                return processReceivedData(data, ref pos);
            }

            if (pos + packetLength > data.Length)
            {   // if received data length < data packet length, return nothing
                String s = BWConverter.BytesToHexString(data);
                return String.Empty;
            }

            byte[] packet = new byte[packetLength];
            Array.Copy(data, pos, packet, 0, packetLength);
            pos += packetLength;

            return BWConverter.BytesToHexString(packet);
        }
        // extract a single data packet from received data
        private byte[] processReceivedDataByte(byte[] data, ref int pos)
        {
            if (data == null || data.Length == 0 || pos >= data.Length) return null;

            // temperary add for debugging
            //String msgT1 = String.Format("data: {0}, pos: {1}", BWConverter.BytesToHexString(data), pos);
            //String debugMsgT1 = "BWSerialPort::processReceivedDataByte(): " + msgT1;
            //BWUtility.DebugLog(debugMsgT1);
            //System.Diagnostics.Debug.WriteLine(msgT1);

            // skip bytes of 0xAA, here assumes the starting byte of a data packet != 0xAA
            while (pos < data.Length && data[pos] == 0xAA) pos++;
            if (pos + minPacketLength > data.Length)
            {   // if received data length < minimum data packet length, return nothing
                return null;
            }

            int packetLength = 256 * data[pos + 3] + data[pos + 2];

            if (packetLength > maxPacketLength)
            {   // wrong packetLength, skip current packet
                errorMsg = BWConverter.BytesToHexString(data);
                errorMsg += "Pos = " + pos.ToString();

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

            // filter
            byte dstAdd = data[pos + 0];
            byte srcAdd = data[pos + 1];
            if (dstAdd != 0x0E || srcAdd != 0x0B)
            {   // not from surface box, skip
                while (pos < data.Length - 3 &&
                    (data[pos] != 0xAA || data[pos + 1] != 0xAA || data[pos + 2] != 0xAA)) pos++;

                return processReceivedDataByte(data, ref pos);
            }

            byte[] packetData = new byte[packetSize];
            Array.Copy(data, pos + 6, packetData, 0, packetSize);
            pos += packetLength;

            //// temperary add for debugging
            //String msgT = String.Format("returned packetData: {0}, pos: {1}", BWConverter.BytesToHexString(packetData), pos);
            //String debugMsgT = "BWSerialPort::processReceivedDataByte(): " + msgT;
            //BWUtility.DebugLog(debugMsgT);

            return packetData;
        }
    }

    public class BWSurfaceValueCan : BWSurfaceCommunicationObject
    {
        private int m_hObject;		 //handle for device
        private bool m_bPortOpen;	 //tells the port status of the device

        // used for drilling monitor
        //private byte[][] dataPacketArray;
        //private int[] dataPacketPos;
        //private const int numberOfBoardAddress = 8;
        //private const int numberOfDataPacketBytes = 255;

        // used for surface board
        private const int packetSize = 8;       // each message has 8 bytes, special for Bitswave DAQ
        private byte[] dataPacketBytes = new byte[16];
        private icsSpyMessage[] stMessages = new icsSpyMessage[2000];   //TempSpace for messages

        private String errorMsg = String.Empty;

        public BWSurfaceValueCan()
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

        public override bool Open()
        {
            //check if the port is already open
            if (m_bPortOpen == true)
            {
                errorMsg = "Can is already open";
                return true;
            }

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
        /// send 8 bytes, used for surface system
        /// </summary>
        /// <param name="data"></param>
        public override void Send(byte[] data)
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
            //if (length <= 8)
            //{   // single frame
            //    sendDataFrame(data);
            //}

            if (length == 8)
            {
                byte dst = BWToolBoardAddress.GetToolBoardAddress(BWEnumToolAddress.Surface, BWEnumBoardAddress.Computer);      // (0x06) Computer
                byte src = BWToolBoardAddress.GetToolBoardAddress(BWEnumToolAddress.Surface, BWEnumBoardAddress.SurfaceBox);    // (0x03) SurfaceBox
                int len = 16;
                BWCommandHeader header = new BWCommandHeader(false, BWCommandHeader.BWEnumCmdObject.CAN, 0, 0);
                BWToolCommand toolCmd = new BWToolCommand(header, data);
                BWDataPacket dataPacket = new BWDataPacket(dst, src, len, toolCmd);
                byte[] dataPacketBytes = dataPacket.ToBytes();
                byte[] byteStart = new byte[8];
                byte[] byteEnd = new byte[8];
                Array.Copy(dataPacketBytes, 0, byteStart, 0, 8);
                Array.Copy(dataPacketBytes, 8, byteEnd, 0, 8);
                sendDataFrame(byteStart, dst, src, BWDataFrame.BWEnumFramePosition.Start);
                System.Threading.Thread.Sleep(5);
                sendDataFrame(byteEnd, dst, src, BWDataFrame.BWEnumFramePosition.End);
            }
        }

        /// <summary>
        /// send > 8 bytes, used for drilling monitor
        /// </summary>
        /// <param name="data"></param>
        public override void Send2(byte[] data)
        {
            if (data == null || data.Length == 0) return;

            // Has the user open neoVI yet?;
            if (m_bPortOpen == false)
            {
                errorMsg = "ValueCAN is not opened";
                //MessageBox.Show(errorMsg);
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
                        //MessageBox.Show(errorMsg);
                        return;
                    }
                    byte[] frameData = new byte[actualLength];
                    Array.Copy(data, pos, frameData, 0, actualLength);
                    sendDataFrame(frameData, dataPacket.DstAddr, dataPacket.SrcAddr, framePos);
                    //for (int i = 0; i < 50000; i++)
                    //{
                    //    double x = Math.Sin(i);
                    //}
                    //System.Threading.Thread.Sleep(1);
                }
            }

        }

        /// <summary>
        /// possibly returns multiple data packets, works for old surface board
        /// </summary>
        /// <returns></returns>
        //public override byte[] Receive_Old()
        //{
        //    if (m_bPortOpen == false)
        //    {
        //        errorMsg = "ValueCAN is not opened";
        //        //MessageBox.Show(errorMsg);
        //        return null;  // do not read messages if we haven't opened neoVI yet
        //    }

        //    // read the messages from the driver
        //    int numMsgs = 0;
        //    int numErrs = 0;
        //    //icsSpyMessage[] stMessages = new icsSpyMessage[2000];   //TempSpace for messages
        //    int rc = icsNeoDll.icsneoGetMessages(m_hObject, ref stMessages[0], ref numMsgs, ref numErrs);
        //    // was the read successful?
        //    if (rc != 1)
        //    {
        //        errorMsg = "Problem Reading Messages";
        //        //MessageBox.Show(errorMsg);
        //        return null;
        //    }

        //    if (numMsgs == 0) return null;

        //    byte[] temp = new byte[numMsgs * packetSize];
        //    int count = 0;
        //    for (int k = 0; k < numMsgs; k++)
        //    {
        //        //Get the byte count
        //        int NBytes = stMessages[k].NumberBytesData;
        //        if (NBytes == 0 || NBytes != packetSize) continue;

        //        // Was it a CAN or other protocol
        //        if (Convert.ToBoolean(stMessages[k].Protocol == Convert.ToInt32(ePROTOCOL.SPY_PROTOCOL_CAN)))
        //        {
        //            // list the arb id
        //            int frameHeader = stMessages[k].ArbIDOrHeader;

        //            BWDataFrame dataFrame = new BWDataFrame(frameHeader);
        //            if (dataFrame.DstAddr == 2 && dataFrame.SrcAddr == 6 ||     // 688, 690, computer -> drilling monitor
        //                dataFrame.DstAddr == 6 && dataFrame.SrcAddr == 2)       // 918       drilling monitor response to computer
        //            {
        //                continue;
        //            }

        //            byte[] dataReceived = new byte[NBytes];
        //            if (NBytes >= 1) dataReceived[0] = stMessages[k].Data1;
        //            if (NBytes >= 2) dataReceived[1] = stMessages[k].Data2;
        //            if (NBytes >= 3) dataReceived[2] = stMessages[k].Data3;
        //            if (NBytes >= 4) dataReceived[3] = stMessages[k].Data4;
        //            if (NBytes >= 5) dataReceived[4] = stMessages[k].Data5;
        //            if (NBytes >= 6) dataReceived[5] = stMessages[k].Data6;
        //            if (NBytes >= 7) dataReceived[6] = stMessages[k].Data7;
        //            if (NBytes >= 8) dataReceived[7] = stMessages[k].Data8;

        //            Array.Copy(dataReceived, 0, temp, count * packetSize, packetSize);
        //            count++;
        //        }
        //    }

        //    if (count == 0) return null;

        //    byte[] data = new byte[count * packetSize];
        //    Array.Copy(temp, data, count * packetSize);

        //    // temperary add for debugging
        //    //String msgT1 = String.Format("data: {0}", BWConverter.BytesToHexString(data));
        //    //String debugMsgT1 = "BWSerialPort::BWSurfaceValueCan(): " + msgT1;
        //    //BWUtility.DebugLog(debugMsgT1);
        //    //System.Diagnostics.Debug.WriteLine(msgT1);

        //    return data;
        //}

        /// <summary>
        /// possibly returns multiple data packets, work for new surface board
        /// Not working
        /// </summary>
        /// <returns></returns>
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
            //icsSpyMessage[] stMessages = new icsSpyMessage[20000];   //TempSpace for messages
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

            //byte[] dataPacketBytes = new byte[16];
            BWDataPacket dataPacket = null;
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

                    BWDataFrame dataFrame = new BWDataFrame(frameHeader);
                    int srcAddr = dataFrame.SrcAddr;
                    if (dataFrame.DstAddr == 2 && dataFrame.SrcAddr == 6 ||     // 688, 690, computer -> drilling monitor
                        dataFrame.DstAddr == 6 && dataFrame.SrcAddr == 2)       // 918       drilling monitor response to computer
                    {
                        continue;
                    }

                    if (dataFrame.DstAddr != 6 || dataFrame.SrcAddr != 3)       // 408, 412 are from surface board
                    {
                        continue;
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

                    //String debugMsg2 = String.Format("{0}", frameHeader);
                    //for (int i = 0; i < dataReceived.Length; i++) debugMsg2 += " " + dataReceived[i];
                    //BWUtility.DebugLog(debugMsg2);

                    switch (dataFrame.FramePos)
                    {
                        case BWDataFrame.BWEnumFramePosition.Single:
                            // all the data from surface board is in 2 packets
                            break;
                        case BWDataFrame.BWEnumFramePosition.Start:
                            // copy first 8 bytes here
                            Array.Copy(dataReceived, 0, dataPacketBytes, 0, packetSize);
                            break;
                        case BWDataFrame.BWEnumFramePosition.Middle:
                            // all the data from surface board is in 2 packets
                            break;
                        case BWDataFrame.BWEnumFramePosition.End:
                            // copy second 8 bytes here
                            Array.Copy(dataReceived, 0, dataPacketBytes, packetSize, packetSize);
                            dataPacket = new BWDataPacket(dataPacketBytes);
                            if (dataPacket.IsValid() == true && dataPacket.PayLoad == packetSize + 8)
                            {
                                Array.Copy(dataPacket.Command.Data, 0, temp, count * packetSize, packetSize);
                                count++;
                            }
                            else
                            {
                                String debugMsg = "BWSurfaceValueCan::Receive(): Invalid data: " + dataPacket.ToHexString();
                                BWUtility.DebugLog(debugMsg);
                            }
                            break;
                        default:
                            break;
                    }
                }
            }

            if (count == 0) return null;

            byte[] data = new byte[count * packetSize];
            Array.Copy(temp, data, count * packetSize);

            return data;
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

            //iBitRateToUse = 250000;
            iBitRateToUse = 100000;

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

        // used for surface system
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

        // used for drilling monitor
        private void sendDataFrame(byte[] frameData, byte dstAddr, byte srcAddr, BWDataFrame.BWEnumFramePosition framePos)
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

            dataFrame.DstAddr = dstAddr;
            //BWToolBoardAddress toolBoardAddress = new BWToolBoardAddress(dstAddr);
            //if (CurrentToolAddress == BWEnumToolAddress.Surface || toolBoardAddress.ToolAddress == CurrentToolAddress)
            //{
            //    dataFrame.DstAddr = dstAddr;
            //}
            //else
            //{   // if not in the same sub network, send to FSK
            //    dataFrame.DstAddr = 0x07;
            //}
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
                //MessageBox.Show(errorMsg);
            }
        }
    }
}
