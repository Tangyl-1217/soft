using System;
using System.Collections.Generic;
using System.Text;
using System.Collections;   // for BitArray
using BWNSUtility;

///
///     Number  Date        Developer   Update
///     1       1/11/2014   SW          replace LWDMaster and Memory by Logging and ToolSpecific in BWEnumCmdObject
///     2       1/11/2014   SW          move BWEnumLWDMasterParameter from BWLWDMasterObject to BWLoggingObject, and delete class BWLWDMasterObject
///     3       1/11/2014   SW          move BWEnumMemoryParameter from BWMemoryObject to BWToolSpecificObject, and delete class BWMemoryObject
///     4       1/11/2014   SW          move BWEnumPowerCommParameter from BWPowerCommObject to BWToolSpecificObject, and delete class BWPowerCommObject

namespace BWNSProtocol
{
    /// <summary>
    /// 11 bits
    /// Priority DstAddr SrcAddr FramePos Reserve
    /// 2 bits   3 bits  3 bits  2 bits   1 bit       
    /// </summary>
    public class BWDataFrame
    {
        public enum BWEnumPriority
        {
            Highest = 0x00,
            High = 0x01,
            Middle = 0x02,
            Low = 0x03,
        }
        public enum BWEnumFramePosition
        {
            Start = 0x00,
            Middle = 0x01,
            End = 0x02,
            Single = 0x03,
        }
        // 11 bits
        // priority dstAddr     srcAddr framePos    M30
        // 2        3           3       2           1
        private const int numberOfBits = 11;
        private BitArray dataFrameBitArray;

        public BWEnumPriority Priority
        {
            get
            {
                return (BWEnumPriority)BWBitArray.GetBitsValue(dataFrameBitArray, 0, 2);
            }
            set
            {
                BWBitArray.SetBitsValue(dataFrameBitArray, 0, 2, (int)value);
            }
        }
        public int DstAddr
        {
            get
            {
                return BWBitArray.GetBitsValue(dataFrameBitArray, 2, 3);
            }

            set
            {
                BWBitArray.SetBitsValue(dataFrameBitArray, 2, 3, (int)value);
            }
        }
        public int SrcAddr
        {
            get
            {
                return BWBitArray.GetBitsValue(dataFrameBitArray, 5, 3);
            }

            set
            {
                BWBitArray.SetBitsValue(dataFrameBitArray, 5, 3, (int)value);
            }
        }
        public BWEnumFramePosition FramePos
        {
            get
            {
                return (BWEnumFramePosition)BWBitArray.GetBitsValue(dataFrameBitArray, 8, 2);
            }

            set
            {
                BWBitArray.SetBitsValue(dataFrameBitArray, 8, 2, (int)value);
            }
        }
        public int M30
        {
            get
            {
                return BWBitArray.GetBitsValue(dataFrameBitArray, 10, 1);
            }

            set
            {
                BWBitArray.SetBitsValue(dataFrameBitArray, 10, 1, (int)value);
            }
        }

        public BWDataFrame()
        {
            dataFrameBitArray = new BitArray(numberOfBits);
        }
        public BWDataFrame(byte[] frame)
        {   // frame[0]->bits 0-7, frame[1]-> bits 8-15, etc ...
            dataFrameBitArray = new BitArray(numberOfBits);
            BWBitArray.SetBitsValue(dataFrameBitArray, 0, 3, frame[0]);
            BWBitArray.SetBitsValue(dataFrameBitArray, 3, 8, frame[1]);
        }
        public BWDataFrame(int frame)
        {
            dataFrameBitArray = new BitArray(numberOfBits);
            BWBitArray.SetBitsValue(dataFrameBitArray, 0, numberOfBits, frame);
        }

        public int ToInt()
        {
            if (dataFrameBitArray == null || dataFrameBitArray.Length != numberOfBits) return 0;

            return BWBitArray.GetBitsValue(dataFrameBitArray, 0, numberOfBits);
        }
    }

    public class BWDataPacket
    {
        // 8 - 65535 bytes
        // DstAddr  SrcAddr PayLoad  Command Data       CRC
        // 1 byte   1 byte  2 bytes  2-65529 bytes      2 bytes
        private const int minNumBytes = 8;
        private const int maxNumBytes = 65535;
        private byte[] dataPacket;

        public byte DstAddr
        {
            get
            {
                byte b = 0x00;
                if (isValidLength() == false) return b;
                return dataPacket[0];
            }
            set
            {
                if (isValidLength() == false) defaultDataPacket(minNumBytes);
                dataPacket[0] = value;
                checkSum();
            }
        }
        public byte SrcAddr
        {
            get
            {
                byte b = 0x00;
                if (isValidLength() == false) return b;
                return dataPacket[1];
            }
            set
            {
                if (isValidLength() == false) defaultDataPacket(minNumBytes);
                dataPacket[1] = value;
                checkSum();
            }
        }
        public int PayLoad
        {
            get
            {
                int b = minNumBytes;
                if (isValidLength() == false) return b;
                return dataPacket[2] + dataPacket[3] * 256;
            }
            set
            {
                if (isValidLength() == false) defaultDataPacket(value);
                dataPacket[2] = Convert.ToByte(value % 256);
                dataPacket[3] = Convert.ToByte(value / 256);
                checkSum();
            }
        }
        public BWToolCommand Command
        {
            get
            {
                if (isValidLength() == false) return new BWToolCommand();
                int payLoad = (int)PayLoad;
                byte[] headerBytes = new byte[2];
                headerBytes[0] = dataPacket[4];
                headerBytes[1] = dataPacket[5];
                BWCommandHeader header = new BWCommandHeader(headerBytes);
                byte[] data = null;
                if (payLoad > minNumBytes)
                {
                    data = new byte[payLoad - minNumBytes];
                    Array.Copy(dataPacket, 6, data, 0, payLoad - minNumBytes);
                }
                BWToolCommand cmd = new BWToolCommand(header, data);
                return cmd;
            }
            set
            {
                if (value == null) return;
                BWCommandHeader header = value.Header;
                byte[] data = value.Data;
                if (header == null) return;
                byte[] headerBytes = header.ToBytes();
                if (headerBytes == null || headerBytes.Length != 2) return;
                int dataLength = (data == null) ? 0 : data.Length;

                if (dataPacket == null || dataPacket.Length < minNumBytes + dataLength)
                {
                    dataPacket = new byte[8 + dataLength];
                }
                Array.Copy(headerBytes, 0, dataPacket, 4, 2);
                if (dataLength > 0) Array.Copy(data, 0, dataPacket, 6, dataLength);
            }
        }

        public BWDataPacket()
        {
            dataPacket = new byte[minNumBytes];
            PayLoad = minNumBytes;
        }

        public BWDataPacket(byte[] dataPacketIn)
        {
            if (dataPacketIn == null || dataPacketIn.Length == 0)
            {
                dataPacket = new byte[minNumBytes];
                PayLoad = minNumBytes;
            }
            else
            {
                dataPacket = new byte[dataPacketIn.Length];
                Array.Copy(dataPacketIn, dataPacket, dataPacketIn.Length);
            }
        }

        public BWDataPacket(byte dst, byte src, int len, BWToolCommand cmd)
        {
            // set the length first, otherwise dataPacket will messed up
            // 
            PayLoad = len;
            Command = cmd;
            DstAddr = dst;
            SrcAddr = src;
        }

        public String ToHexString()
        {
            String hex = String.Empty;

            hex = BWNSUtility.BWConverter.BytesToHexString(dataPacket);
            hex = BWNSUtility.BWConverter.AddSpacesToHexString(hex);

            return hex;
        }

        public byte[] ToBytes()
        {
            return dataPacket;
        }

        /// <summary>
        /// check to see if the received dataPacket is the response to the sent dataPacket.
        /// The result does not depend on which is request and which is response dataPacket.
        /// </summary>
        /// <param name="sent">sent dataPacket</param>
        /// <param name="received">received dataPacket</param>
        /// <returns></returns>
        public static bool VerifyDataPacket(BWDataPacket sent, BWDataPacket received)
        {
            if (sent == null || received == null) return false;

            //if (sent.SrcAddr != received.DstAddr ||
            //    sent.DstAddr != received.SrcAddr) return false;

            // don't check send.SrcAddr, because it has been changed when the packet was sent
            //if (sent.DstAddr != received.SrcAddr) return false;

            if (sent.Command.Header.IsResponse == received.Command.Header.IsResponse ||
                sent.Command.Header.CmdObject != received.Command.Header.CmdObject ||
                sent.Command.Header.Parameter != received.Command.Header.Parameter) return false;

            return true;

        }

        /// <summary>
        /// help to build a resistivity logging data packet.
        /// isResponse: false
        /// dstAddr: 0x19 - Res, DataProcess
        /// srcAddr: 0x0E - Surface, Computer
        /// length: 8
        /// cmdObj: Logging
        /// ret: 0
        /// data: null
        /// </summary>
        /// <param name="param"></param>
        /// <returns>a requset resistivity logging data packet</returns>
        public static BWDataPacket LoggingCommand(int param)
        {
            byte dstAddr = BWToolBoardAddress.GetToolBoardAddress(BWEnumToolAddress.Resisitivity, BWEnumBoardAddress.DataProcess);  // 0x19 Res, DataProcess;

            return LoggingCommand(dstAddr, param);
        }
        /// <summary>
        /// help to build a resistivity logging data packet.
        /// isResponse: false
        /// srcAddr: 0x0E - Surface, Computer
        /// length: 8
        /// cmdObj: Logging
        /// ret: 0
        /// data: null
        /// </summary>
        /// <param name="dstAddr"></param>
        /// <param name="param"></param>
        /// <returns>a requset resistivity logging data packet</returns>
        public static BWDataPacket LoggingCommand(byte dstAddr, int param)
        {
            byte srcAddr = BWToolBoardAddress.GetToolBoardAddress(BWEnumToolAddress.Surface, BWEnumBoardAddress.Computer);          // 0x0E Surface, Computer
            int length = 8;
            bool isResponse = false;
            BWCommandHeader.BWEnumCmdObject cmdObj = BWCommandHeader.BWEnumCmdObject.Logging;
            //int param = 0;
            int ret = 0;
            BWCommandHeader header = new BWCommandHeader(isResponse, cmdObj, param, ret);
            BWToolCommand cmd = new BWToolCommand(header, null);
            BWDataPacket dataPacket = new BWDataPacket(dstAddr, srcAddr, length, cmd);

            return dataPacket;
        }

        public static BWDataPacket GenerateBootloaderDataPacket(int param, byte[] data)
        {
            byte dst = BWToolBoardAddress.GetToolBoardAddress(BWEnumToolAddress.Bootloader, BWEnumBoardAddress.AllBoards);    // (0x09) Boardloader AllBoards
            return GenerateBootloaderDataPacket(dst, param, data);
        }
        public static BWDataPacket GenerateBootloaderDataPacket(byte dst, int param, byte[] data)
        {
            byte src = BWToolBoardAddress.GetToolBoardAddress(BWEnumToolAddress.Surface, BWEnumBoardAddress.Computer);    // (0x0E) Surface Computer

            int len = 8 + ((data == null) ? 0 : data.Length);
            BWCommandHeader.BWEnumCmdObject cmdObject = BWCommandHeader.BWEnumCmdObject.Bootloader;
            int ret = 0;
            BWCommandHeader header = new BWCommandHeader(false, cmdObject, param, ret);
            BWToolCommand toolCmd = new BWToolCommand(header, data);
            BWDataPacket dataPacket = new BWDataPacket(dst, src, len, toolCmd);

            return dataPacket;
        }

        public static BWDataPacket StartMaster()
        {
            byte dst = BWToolBoardAddress.GetToolBoardAddress(BWEnumToolAddress.MWD, BWEnumBoardAddress.LWDMaster);
            byte src = BWToolBoardAddress.GetToolBoardAddress(BWEnumToolAddress.Surface, BWEnumBoardAddress.Computer);
            BWCommandHeader.BWEnumCmdObject cmdObj = BWCommandHeader.BWEnumCmdObject.Logging;
            int param = (int)BWLoggingObject.BWEnumLWDMasterParameter.StartMaster;
            byte[] data = null;

            // start master
            return BWDataPacket.GenerateDataPacket(dst, cmdObj, param, data);
        }
        public static BWDataPacket StopMaster()
        {
            byte dst = BWToolBoardAddress.GetToolBoardAddress(BWEnumToolAddress.MWD, BWEnumBoardAddress.LWDMaster);
            byte src = BWToolBoardAddress.GetToolBoardAddress(BWEnumToolAddress.Surface, BWEnumBoardAddress.Computer);
            BWCommandHeader.BWEnumCmdObject cmdObj = BWCommandHeader.BWEnumCmdObject.Logging;
            int param = (int)BWLoggingObject.BWEnumLWDMasterParameter.StopMaster;
            byte[] data = null;

            // stop master
            return BWDataPacket.GenerateDataPacket(dst, cmdObj, param, data);
        }
        public static BWDataPacket StartMwd()
        {
            byte dst = BWToolBoardAddress.GetToolBoardAddress(BWEnumToolAddress.MWD, BWEnumBoardAddress.MWD);
            byte src = BWToolBoardAddress.GetToolBoardAddress(BWEnumToolAddress.Surface, BWEnumBoardAddress.Computer);
            BWCommandHeader.BWEnumCmdObject cmdObj = BWCommandHeader.BWEnumCmdObject.Logging;
            int param = (int)BWLoggingObject.BWEnumLoggingParameterMwd.StartDataAcquisition;
            byte[] data = null;

            // start Mwd
            return BWDataPacket.GenerateDataPacket(dst, cmdObj, param, data);
        }
        public static BWDataPacket StopMwd()
        {
            byte dst = BWToolBoardAddress.GetToolBoardAddress(BWEnumToolAddress.MWD, BWEnumBoardAddress.MWD);
            byte src = BWToolBoardAddress.GetToolBoardAddress(BWEnumToolAddress.Surface, BWEnumBoardAddress.Computer);
            BWCommandHeader.BWEnumCmdObject cmdObj = BWCommandHeader.BWEnumCmdObject.Logging;
            int param = (int)BWLoggingObject.BWEnumLoggingParameterMwd.StopDataAcquisition;
            byte[] data = null;

            // stop Mwd
            return BWDataPacket.GenerateDataPacket(dst, cmdObj, param, data);
        }
        public static BWDataPacket MwdEnterFastMode()
        {
            byte dst = BWToolBoardAddress.GetToolBoardAddress(BWEnumToolAddress.MWD, BWEnumBoardAddress.MWD);
            byte src = BWToolBoardAddress.GetToolBoardAddress(BWEnumToolAddress.Surface, BWEnumBoardAddress.Computer);
            BWCommandHeader.BWEnumCmdObject cmdObj = BWCommandHeader.BWEnumCmdObject.Logging;
            int param = (int)BWLoggingObject.BWEnumLoggingParameterMwd.EnterFastMode;
            byte[] data = null;

            return BWDataPacket.GenerateDataPacket(dst, cmdObj, param, data);
        }
        public static BWDataPacket MwdEnterRegularMode()
        {
            byte dst = BWToolBoardAddress.GetToolBoardAddress(BWEnumToolAddress.MWD, BWEnumBoardAddress.MWD);
            byte src = BWToolBoardAddress.GetToolBoardAddress(BWEnumToolAddress.Surface, BWEnumBoardAddress.Computer);
            BWCommandHeader.BWEnumCmdObject cmdObj = BWCommandHeader.BWEnumCmdObject.Logging;
            int param = (int)BWLoggingObject.BWEnumLoggingParameterMwd.EnterRegularMode;
            byte[] data = null;

            return BWDataPacket.GenerateDataPacket(dst, cmdObj, param, data);
        }
        public static BWDataPacket StartDsp()
        {
            byte dst = BWToolBoardAddress.GetToolBoardAddress(BWEnumToolAddress.Resisitivity, BWEnumBoardAddress.DataProcess);
            byte src = BWToolBoardAddress.GetToolBoardAddress(BWEnumToolAddress.Surface, BWEnumBoardAddress.Computer);
            BWCommandHeader.BWEnumCmdObject cmdObj = BWCommandHeader.BWEnumCmdObject.Logging;
            int param = (int)BWLoggingObject.BWEnumLoggingParameterDSP.StartDataAcquisition;
            byte[] data = null;

            // start Dsp
            return BWDataPacket.GenerateDataPacket(dst, cmdObj, param, data);
        }
        public static BWDataPacket StopDsp()
        {
            byte dst = BWToolBoardAddress.GetToolBoardAddress(BWEnumToolAddress.Resisitivity, BWEnumBoardAddress.DataProcess);
            byte src = BWToolBoardAddress.GetToolBoardAddress(BWEnumToolAddress.Surface, BWEnumBoardAddress.Computer);
            BWCommandHeader.BWEnumCmdObject cmdObj = BWCommandHeader.BWEnumCmdObject.Logging;
            int param = (int)BWLoggingObject.BWEnumLoggingParameterDSP.StopDataAcquisition;
            byte[] data = null;

            // stop Dsp
            return BWDataPacket.GenerateDataPacket(dst, cmdObj, param, data);
        }

        // NearBit
        public static BWDataPacket NBStartBCMaster()
        {
            byte dst = BWToolBoardAddress.GetToolBoardAddress(BWEnumToolAddress.BWNB, BWEnumBoardAddress.NBBatteryControl);
            byte src = BWToolBoardAddress.GetToolBoardAddress(BWEnumToolAddress.Surface, BWEnumBoardAddress.Computer);
            BWCommandHeader.BWEnumCmdObject cmdObj = BWCommandHeader.BWEnumCmdObject.ToolSpecific;
            int param = (int)BWToolSpecificObject.BWEnumNearBitBatteryControlParameter.TurnOnBCMaster;
            byte[] data = null;

            // start master
            return BWDataPacket.GenerateDataPacket(dst, cmdObj, param, data);
        }
        public static BWDataPacket NBStopBCMaster()
        {
            byte dst = BWToolBoardAddress.GetToolBoardAddress(BWEnumToolAddress.BWNB, BWEnumBoardAddress.NBBatteryControl);
            byte src = BWToolBoardAddress.GetToolBoardAddress(BWEnumToolAddress.Surface, BWEnumBoardAddress.Computer);
            BWCommandHeader.BWEnumCmdObject cmdObj = BWCommandHeader.BWEnumCmdObject.ToolSpecific;
            int param = (int)BWToolSpecificObject.BWEnumNearBitBatteryControlParameter.TurnOffBCMaster;
            byte[] data = null;

            // stop master
            return BWDataPacket.GenerateDataPacket(dst, cmdObj, param, data);
        }
        public static BWDataPacket NBTurnOnSleepMode()
        {
            byte dst = BWToolBoardAddress.GetToolBoardAddress(BWEnumToolAddress.BWNB, BWEnumBoardAddress.NBBatteryControl);
            byte src = BWToolBoardAddress.GetToolBoardAddress(BWEnumToolAddress.Surface, BWEnumBoardAddress.Computer);
            BWCommandHeader.BWEnumCmdObject cmdObj = BWCommandHeader.BWEnumCmdObject.ToolSpecific;
            int param = (int)BWToolSpecificObject.BWEnumNearBitBatteryControlParameter.TurnOnSleepMode;
            byte[] data = null;

            return BWDataPacket.GenerateDataPacket(dst, cmdObj, param, data);
        }
        public static BWDataPacket NBTurnOffSleepMode()
        {
            byte dst = BWToolBoardAddress.GetToolBoardAddress(BWEnumToolAddress.BWNB, BWEnumBoardAddress.NBBatteryControl);
            byte src = BWToolBoardAddress.GetToolBoardAddress(BWEnumToolAddress.Surface, BWEnumBoardAddress.Computer);
            BWCommandHeader.BWEnumCmdObject cmdObj = BWCommandHeader.BWEnumCmdObject.ToolSpecific;
            int param = (int)BWToolSpecificObject.BWEnumNearBitBatteryControlParameter.TurnOffSleepMode;
            byte[] data = null;

            return BWDataPacket.GenerateDataPacket(dst, cmdObj, param, data);
        }
        public static BWDataPacket NBGetStatusData()
        {
            byte dst = BWToolBoardAddress.GetToolBoardAddress(BWEnumToolAddress.BWNB, BWEnumBoardAddress.NBBatteryControl);
            byte src = BWToolBoardAddress.GetToolBoardAddress(BWEnumToolAddress.Surface, BWEnumBoardAddress.Computer);
            BWCommandHeader.BWEnumCmdObject cmdObj = BWCommandHeader.BWEnumCmdObject.Logging;
            int param = (int)BWLoggingObject.BWEnumLoggingParameterNearBitBatteryControl.GetAllData;
            byte[] data = null;

            return BWDataPacket.GenerateDataPacket(dst, cmdObj, param, data);
        }
        public static BWDataPacket NBSyncBCTime()
        {
            byte dst = BWToolBoardAddress.GetToolBoardAddress(BWEnumToolAddress.BWNB, BWEnumBoardAddress.NBBatteryControl);
            byte src = BWToolBoardAddress.GetToolBoardAddress(BWEnumToolAddress.Surface, BWEnumBoardAddress.Computer);
            BWCommandHeader.BWEnumCmdObject cmdObj = BWCommandHeader.BWEnumCmdObject.RTClock;
            int param = (int)BWRTClockObject.BWRTClockParameter.SetRTClock;
            byte[] data = BWRTClockObject.DateTimeToBytes(DateTime.Now);

            return BWDataPacket.GenerateDataPacket(dst, cmdObj, param, data);
        }
        public static BWDataPacket NBGetBCTime()
        {
            byte dst = BWToolBoardAddress.GetToolBoardAddress(BWEnumToolAddress.BWNB, BWEnumBoardAddress.NBBatteryControl);
            byte src = BWToolBoardAddress.GetToolBoardAddress(BWEnumToolAddress.Surface, BWEnumBoardAddress.Computer);
            BWCommandHeader.BWEnumCmdObject cmdObj = BWCommandHeader.BWEnumCmdObject.RTClock;
            int param = (int)BWRTClockObject.BWRTClockParameter.GetRTClock;
            byte[] data = null;

            return BWDataPacket.GenerateDataPacket(dst, cmdObj, param, data);
        }

        public static BWDataPacket GenerateDataPacket(byte dst, BWCommandHeader.BWEnumCmdObject cmdObject, int param, byte[] data)
        {
            byte src = BWToolBoardAddress.GetToolBoardAddress(BWEnumToolAddress.Surface, BWEnumBoardAddress.Computer);    // (0x0E) Surface Computer

            int len = 8 + ((data == null) ? 0 : data.Length);
            int ret = 0;
            BWCommandHeader header = new BWCommandHeader(false, cmdObject, param, ret);
            BWToolCommand toolCmd = new BWToolCommand(header, data);
            BWDataPacket dataPacket = new BWDataPacket(dst, src, len, toolCmd);

            return dataPacket;
        }

        /// <summary>
        /// update check sum, and returns it
        /// </summary>
        /// <returns>check sum as a 2 bytes array</returns>
        private byte[] checkSum()
        {
            if (isValidLength() == false) return null;

            int len = (int)PayLoad;
            byte[] data = new byte[len - 2];
            byte[] checkSum = new byte[2];
            Array.Copy(dataPacket, 0, data, 0, len - 2);
            Array.Copy(dataPacket, len - 2, checkSum, 0, 2);

            Crc16 crc16 = new Crc16();
            byte[] checkSumCalc = crc16.ComputeChecksumBytes(data);
            Array.Copy(checkSumCalc, 0, dataPacket, len - 2, 2);
            return checkSumCalc;
        }

        /// <summary>
        /// check dataPacket length against payload
        /// </summary>
        /// <returns></returns>
        private bool isValidLength()
        {
            if (dataPacket == null ||
                dataPacket.Length < minNumBytes ||
                dataPacket.Length > maxNumBytes) return false;
            int payLoad = dataPacket[2] + dataPacket[3] * 256;
            if (dataPacket.Length != payLoad) return false;

            return true;
        }

        /// <summary>
        /// check dataPacket length against payload and check checksum
        /// </summary>
        /// <returns></returns>
        public bool IsValid()
        {
            if (isValidLength() == false) return false;

            int len = (int)PayLoad;
            byte[] data = new byte[len - 2];
            byte[] checkSum = new byte[2];
            Array.Copy(dataPacket, 0, data, 0, len - 2);
            Array.Copy(dataPacket, len - 2, checkSum, 0, 2);

            Crc16 crc16 = new Crc16();
            byte[] checkSumCalc = crc16.ComputeChecksumBytes(data);
            if ((checkSumCalc[0] == checkSum[0]) &&
                (checkSumCalc[1] == checkSum[1])) return true;
            else return false;
        }

        private void defaultDataPacket(int length)
        {
            if (length < minNumBytes || length > maxNumBytes) length = minNumBytes;
            dataPacket = new byte[length];
            dataPacket[2] = Convert.ToByte(length % 256);
            dataPacket[3] = Convert.ToByte(length / 256);
        }
    }

    public class BWToolCommand
    {
        // 2 - 65529 bytes
        // Header   Data
        // 2 bytes  0-65527 bytes
        private byte[] command;

        public BWCommandHeader Header
        {
            get
            {
                if (command == null || command.Length < 2) return new BWCommandHeader();
                return new BWCommandHeader(command);
            }
            set
            {
                byte[] b = value.ToBytes();
                if (b == null || b.Length < 2) return;
                if (command == null || command.Length < 2) command = new byte[2];
                command[0] = b[0];
                command[1] = b[1];
            }
        }

        public byte[] Data
        {
            get
            {
                if (command == null || command.Length <= 2) return null;
                byte[] data = new byte[command.Length - 2];
                Array.Copy(command, 2, data, 0, command.Length - 2);
                return data;
            }
            set
            {
                if (value == null || value.Length == 0) return;
                if (command == null || command.Length < 2)
                {
                    command = new byte[2 + value.Length];
                    Array.Copy(value, 0, command, 2, value.Length);
                }
                else if (command.Length < 2 + value.Length)
                {
                    byte[] temp = new byte[2];
                    Array.Copy(command, temp, 2);
                    command = new byte[2 + value.Length];
                    Array.Copy(temp, command, 2);
                    Array.Copy(value, 0, command, 2, value.Length);
                }
                else
                {
                    Array.Copy(value, 0, command, 2, value.Length);
                }
            }
        }

        public BWToolCommand()
        {
            command = new byte[2];
        }

        public BWToolCommand(BWCommandHeader header, byte[] data)
        {
            if (header == null || data == null)
            {
                command = new byte[2];
                Header = header;
                return;
            }

            command = new byte[2 + data.Length];
            Header = header;
            Data = data;
        }
    }

    public class BWCommandHeader
    {
        /// <summary>
        /// Also make changes in the static functions if enum changes
        /// </summary>
        public enum BWEnumCmdObject
        {
            RS232       = 0x00,
            CAN         = 0x01,
            USB         = 0x02,
            FSKModem    = 0x03,
            MudPulser   = 0x04,
            BoardInfo   = 0x05,
            RTClock     = 0x06,
            Logging     = 0x07,
            //LWDMaster   = 0x07,         // LWDMaster = Logging ??
            Diagnostic  = 0x08,
            M30Data     = 0x09,
            Bootloader  = 0x0A,
            ToolSpecific= 0x0B,
            NearBitMemory = 0x0C,         // NearBitMemory = ToolSpecific + 1
            //Memory      = 0x0B,         // Memory = ToolSpecific ??
            Count       = 0x0C,
        }
        public static int numberOfCmdObjects = 13;
        public static String[] GetCmdObjectDropDownList()
        {
            String[] ddl = new String[numberOfCmdObjects];
            ddl[0] = "(0x00) RS232";
            ddl[1] = "(0x01) CAN";
            ddl[2] = "(0x02) USB";
            ddl[3] = "(0x03) FSKModem";
            ddl[4] = "(0x04) MudPulser";
            ddl[5] = "(0x05) BoardInfo";
            ddl[6] = "(0x06) RTClock";
            ddl[7] = "(0x07) Logging";
            ddl[8] = "(0x08) Diagnostic";
            ddl[9] = "(0x09) M30Data";
            ddl[10] = "(0x0A) Bootloader";
            ddl[11] = "(0x0B) ToolSpecific";
            ddl[12] = "(0x0C) Count";

            return ddl;
        }
        public static BWEnumCmdObject GetCmdObject(int index)
        {
            switch (index)
            {
                case 0: return BWEnumCmdObject.RS232;
                case 1: return BWEnumCmdObject.CAN;
                case 2: return BWEnumCmdObject.USB;
                case 3: return BWEnumCmdObject.FSKModem;
                case 4: return BWEnumCmdObject.MudPulser;
                case 5: return BWEnumCmdObject.BoardInfo;
                case 6: return BWEnumCmdObject.RTClock;
                case 7: return BWEnumCmdObject.Logging;
                case 8: return BWEnumCmdObject.Diagnostic;
                case 9: return BWEnumCmdObject.M30Data;
                case 10: return BWEnumCmdObject.Bootloader;
                case 11: return BWEnumCmdObject.ToolSpecific;
                case 12: return BWEnumCmdObject.Count;
                default: return BWEnumCmdObject.MudPulser;
            }
        }

        // 16 bits
        // Response Reserve Object  Parameter   Return
        // 1 bit    2 bits  5 bits  4 bits      4 bits
        private const int length = 16;
        private BitArray commandHeader;

        public bool IsResponse
        {
            get { return commandHeader.Get(0); }
            set { commandHeader.Set(0, value); }
        }
        public BWEnumCmdObject CmdObject
        {
            get { return (BWEnumCmdObject)BWBitArray.GetBitsValue(commandHeader, 3, 5); }
            set { BWBitArray.SetBitsValue(commandHeader, 3, 5, (int)value); }
        }
        public int Parameter
        {
            get { return BWBitArray.GetBitsValue(commandHeader, 8, 4); }
            set { BWBitArray.SetBitsValue(commandHeader, 8, 4, (int)value); }
        }
        public int Return
        {
            get { return BWBitArray.GetBitsValue(commandHeader, 12, 4); }
            set { BWBitArray.SetBitsValue(commandHeader, 12, 4, (int)value); }
        }

        public BWCommandHeader()
        {
            commandHeader = new BitArray(length);
            IsResponse = false;
            CmdObject = BWEnumCmdObject.BoardInfo;
        }

        public BWCommandHeader(byte[] bytes)
        {
            if (bytes == null || bytes.Length == 0)
            {
                commandHeader = new BitArray(length);
                return;
            }

            byte[] b = new byte[2];
            b[0] = bytes[0];
            if (bytes.Length >= 2) b[1] = bytes[1];

            // commandHeader = new BitArray(b); -- incorrect
            commandHeader = new BitArray(length);
            BWBitArray.SetBitsValue(commandHeader, 0, 8, b[0]);
            BWBitArray.SetBitsValue(commandHeader, 8, 8, b[1]);
        }

        public BWCommandHeader(bool isResponse, BWEnumCmdObject cmdObj,
            int param, int ret)
        {
            commandHeader = new BitArray(length);
            IsResponse = isResponse;
            CmdObject = cmdObj;
            Parameter = param;
            Return = ret;
        }

        public String ToHexString()
        {
            if (commandHeader == null || commandHeader.Length < 16) return String.Empty;

            String hex = String.Empty;
            int value = BWBitArray.GetBitsValue(commandHeader, 0, 8);
            String s = BWNSUtility.BWConverter.DecimalToBase(value, 16);
            if (s.Length == 1) s = "0" + s;
            hex = s;

            value = BWBitArray.GetBitsValue(commandHeader, 8, 8);
            s = BWNSUtility.BWConverter.DecimalToBase(value, 16);
            if (s.Length == 1) s = "0" + s;
            hex += " " + s;

            return hex;
        }
        public byte[] ToBytes()
        {
            if (commandHeader == null || commandHeader.Length < 16) return null;

            byte[] b = new byte[2];
            int value = BWBitArray.GetBitsValue(commandHeader, 0, 8);
            b[0] = (byte)value;
            value = BWBitArray.GetBitsValue(commandHeader, 8, 8);
            b[1] = (byte)value;

            return b;
        }
    }

    // command objects

    ////////////////////////////////////////////////////////////////////////////
    //  Object ID	Object name	        Description
    //  =========   ===========         ===========
    //  0	        OBJ_RS232	        Serial port communication protocol object
    //  1	        OBJ_CAN	            CAN bus communication protocol object
    //  2	        OBJ_USB	            USB communication protocol object
    //  3	        OBJ_FSKMODEM	    FSK modem communication protocol object
    //  4	        OBJ_MUDPULSER	    Mud pulser communication protocol object 
    //  5	        OBJ_BOARDINFO	    Board information object
    //  6	        OBJ_RTC	            Real time clock object
    //  7	        OBJ_LOGGING	        Logging object
    //  8	        OBJ_DIAGNOSTIC	    Tool diagnostic object
    //  9	        OBJ_M30DATA	        M30 data object
    //  10	        OBJ_BOOTLOADER	    Boot loader object
    //  11	        OBJ_TOOLSPECIFIC	Tool specific object
    /////////////////////////////////////////////////////////////////////////////
    
    public class BWCANObject
    {
        public enum BWEnumCANParameter
        {
            GetBaudRate = 0x00,         // Response: 2 bytes (250 -> 250 kbps)
        }
    }

    public class BWUSBObject
    {
        public enum BWEnumUSBParameter
        {
            SetUSBForwardObject = 0x00,         // Request: 1 byte (1 CAN bus, 2 F33 interface)
            GetUSBForwardObject = 0x01,         // Response: 1 byte (1 CAN bus, 2 F33 interface)
        }
    }

    public class BWMudPulserObject
    {
        public enum BWEnumMudPulserParameter
        {
            SetBasicParameters = 0x00,     // Request: 4 bytes (2 pulse width, 1 init time delay, 1 sync time delay)
            GetBasicParameters = 0x01,     // Response: 4 bytes (2 pulse width, 1 init time delay, 1 sync time delay)
            SetFidSequences = 0x02,     // Request: 36 bytes (3 x 12 bytes: 2 seq# and loop index, 5 x 2 bytes: Fid and repeat)
            GetFidSequences = 0x03,     // Response: 36 bytes (3 x 12 bytes: 2 seq# and loop index, 5 x 2 bytes: Fid and repeat)
            SetFidDataTable = 0x04,     // Request: N bytes (1 Fid, 1 # of data, n x 14 bytes)
            GetFidDataTableByFid = 0x05,     // Request: 1 byte (1 Fid)
            // Response: N bytes (?)
        }
    }

    public class BWBoardInfoObject
    {
        public enum BWEnumBoardInfoParameter
        {
            BoardParameter = 0x00,     // 22 bytes
            BoardAddress = 0x01,     // 1 byte
            BoardPCBVersion = 0x02,     // 1 char
            BoardSerialNumber = 0x03,     // 16 chars
            FirmwareMajorVersion = 0x04,     // 1 byte
            FirmwareMinorVersion = 0x05,     // 1 byte
            FirmwareBuildVersion = 0x06,     // 2 bytes
            FirmwareDateTime = 0x07,     // 17 chars
        }

        //private byte[] boardInfo;

        //public Byte BoardAddress;
        //public Char BoardPCBVersion;
        //public String BoardSerialNumber;
        //public Byte FirmwareMajorVersion;
        //public Byte FirmwareMinorVersion;
        //public ushort FirmwareBuildVersion;
        //public String FirmwareDateTime;

        public static String GetBoardInfo(BWEnumBoardInfoParameter param, byte[] data)
        {
            StringBuilder sb = new StringBuilder();

            switch (param)
            {
                case BWEnumBoardInfoParameter.BoardParameter:
                    if (data == null || data.Length != 22) return String.Empty;
                    sb.AppendLine(String.Format("Address: (0x{0:X})", data[0]));
                    sb.AppendLine(String.Format("PCB Version: ({0})", (char)(data[1])));

                    String hexString = BWNSUtility.BWConverter.BytesToHexString(data);
                    hexString = BWNSUtility.BWConverter.AddSpacesToHexString(hexString);
                    String ascString = BWNSUtility.BWConverter.HEXStringToASCString(hexString);
                    //String sn = String.Empty;
                    //for (int i = 2; i < 18; i += 2)
                    //{
                    //    byte[] ba = new byte[2];
                    //    Array.Copy(data, i, ba, 0, 2);
                    //    int v = (int)ba[0] * 16 + (int)ba[1];
                    //    sn += (char)v;
                    //}
                    ascString = ascString.Substring(2, 16);
                    int pos = ascString.IndexOf("\0");
                    if (pos >= 0) ascString = ascString.Substring(0, pos);
                    sb.AppendLine(String.Format("Serial #: ({0})", ascString));
                    //sb.AppendLine(String.Format("Firmware: ({0}.{1}.{2}{3})", data[18], data[19], data[20], data[21]));
                    short revision = BWConverter.BytesToShort(data, 20); // data[21] * 256 + data[20];
                    sb.AppendLine(String.Format("Firmware: ({0}.{1}.{2})", data[18], data[19], revision));
                    break;
                case BWEnumBoardInfoParameter.BoardAddress:
                    if (data == null || data.Length != 1) return String.Empty;
                    sb.AppendLine(String.Format("Address: (0x{0:X})", data[0]));
                    break;
                case BWEnumBoardInfoParameter.BoardPCBVersion:
                    if (data == null || data.Length != 1) return String.Empty;
                    sb.AppendLine(String.Format("Address: (0x{0:X})", (char)(data[0])));
                    break;
                case BWEnumBoardInfoParameter.BoardSerialNumber:
                    if (data == null || data.Length != 16) return String.Empty;
                    hexString = BWNSUtility.BWConverter.BytesToHexString(data);
                    hexString = BWNSUtility.BWConverter.AddSpacesToHexString(hexString);
                    ascString = BWNSUtility.BWConverter.HEXStringToASCString(hexString);
                    sb.AppendLine(String.Format("Serial #: ({0})", ascString.Substring(0, 16)));
                    break;
                default:
                    break;
            }

            return sb.ToString();
        }
        public static String GetBoardInfo(int param, byte[] data)
        {
            return GetBoardInfo((BWEnumBoardInfoParameter)param, data);
        }
    }

    public class BWRTClockObject
    {
        public enum BWRTClockParameter
        {
            SetRTClock = 0x00,     // Request: 6 bytes (2 time, 2 msec)
            // Response: 0: success, 1: invalid data
            GetRTClock = 0x01,     // Response: 6 bytes (2 time, 2 msec)
        }

        /// <summary>
        /// converts byte array of 6 elements to data time
        /// </summary>
        /// <param name="data">data.Length must be larger than 6, first 2 bytes is useless, next 4 byte is seconds</param>
        /// <returns></returns>
        public static DateTime BytesToDateTime(byte[] data)
        {
            DateTime dateTime = new DateTime(1970, 1, 1);
            if (data == null || data.Length == 0) return dateTime;
            // data.Length must be larger than 6, first 2 bytes is useless, next 4 byte is seconds
            if (data.Length < 6) return dateTime;

            int pos = 0;
            int seconds = BWConverter.BytesToInt(data, pos);
            int milliseconds = BWConverter.BytesToShort(data, pos + 4);
            if (seconds < 0 || milliseconds < 0) return dateTime;

            dateTime = dateTime.AddSeconds(seconds + milliseconds / 1000.0);

            return dateTime;
        }
        /// <summary>
        /// converts date time to byte array of 6 elements
        /// </summary>
        /// <param name="dateTime"></param>
        /// <returns></returns>
        public static byte[] DateTimeToBytes(DateTime dateTime)
        {
            byte[] data = new byte[6];

            TimeSpan ts = dateTime - new DateTime(1970, 1, 1);
            int seconds = (int)ts.TotalSeconds;
            //int msec = ts.Milliseconds;

            byte[] temp = BWNSUtility.BWConverter.IntToBytes(seconds);
            //// reverse the order
            //for (int i = 0; i < 4; i++) data[i] = temp[3 - i];
            ////temp = BWNSUtility.Converter.IntToBytes(msec);
            Array.Copy(temp, data, 4);
            data[4] = data[5] = 0;

            return data;
        }
    }

    public class BWLoggingObject
    {
        public enum BWEnumLoggingParameterDSP
        {
            StartDataAcquisition = 0x00,     // Response: 0: success, 4: already started
            StopDataAcquisition = 0x01,     // Response: 0: success, 4: already stopped
            SetParameters = 0x02,     // Request: 5 bytes (1 working mode, 2 repeat time, 2 sampling interval)
            // Response: 0: success, 5: action prohibited, 2: invalid data 
            GetParameters = 0x03,     // Response: 5 bytes (1 working mode, 2 repeat time, 2 sampling interval)
            GetData = 0x04,     // Response: 96 bytes (2 bytes x 32 raw data, 4 bytes x 8 compensated data)
            GetRawData = 0x05,     // Response: 64 bytes (2 bytes x 32 raw data)
                                               // 66 bytes (+2 bytes temperature)
            GetStatus = 0x06,     // Response: 2 bytes (1 working mode, 1 sampling mode)
            //SetWorkingMode          = 0x07,     // Request: 1 byte, 0: Normal (downhole), 1: Tuning (surface), 2: Air-hang (surface), 3: Test
            //                                    // Response: 0: success, 0xf: Object specific error code followed?
            //GetFMDataAt             = 0x08,     // Request: 2 bytes index of records in flash memory buffer
            //                                    // Response: 70 bytes (2 0x55 0x55, 4 time, 64 data)
            //InitFMAttributes        = 0x09,     // Request: 16 bytes (all 0's)
            //                                    // Response: (0: success, 0x0f: failed)
            //GetFMAttributes         = 0x0A,     // Response: 16 bytes (4 total records, 2 available records, 4 begin time, 4 end time, 2 current measurement pointer)
            //EraseFlashMemory        = 0x0B,     // Response: (0: success, 0x0f failed)
            WriteAirHangData = 0x07,     // Request: 64 bytes
            // Response: (0: success, 0x0f failed)
            ReadAirHangData = 0x08,      // Response: 64 bytes

            StartBWRX = 0x0B,           // Response: 0: success, 4: already started
            GetBWRXData = 0x0C,         // Request: 1 byte, 0, 1, 2, 3
                                        // Response: 257 bytes (64 x 4 BWRX data, 1 byte parameter)
            EnterBWRX = 0x0E,           // Response: 0: success, invalid otherwise
        }

        public enum BWEnumLoggingParameterSignalGenerator
        {
            StartDataAcquisition = 0x00,     // Response: 0: success, 4: already started
            StopDataAcquisition = 0x01,     // Response: 0: success, 4: already stopped
            SetParameters = 0x02,     // Request: 13 bytes (4 start freq, 4 end freq, 4 step freq, 1 transmitter)
            // Response: 0: success, 1: failed
            GetParameters = 0x03,     // Response: 13 bytes (4 start freq, 4 end freq, 4 step freq, 1 transmitter)
            GetData = 0x04,     // Response: 0 byte (no data returned for Signal Generator)
            GetRawData = 0x05,     // Response: 0 byte (no data returned for Signal Generator)
            GetWorkingMode = 0x06,     // Response: 1 bytes (1 sampling mode)
            EnterBWRX = 0x0B,       // Response: 0: success, invalid otherwise
        }

        public enum BWEnumLoggingParameterGamma
        {
            StartCounterCollection = 0x00,     // Response: 0: success, 4: already started
            StopCounterCollection = 0x01,     // Response: 0: success, 4: already stopped
            SetParameters = 0x02,     // Request: 1 byte (sampling interval, 4, 8, or 16 seconds)
            // Response: 0: success, 1: failed
            GetParameters = 0x03,     // Response: 1 byte (sampling interval, 4, 8, or 16 seconds)
            GetData = 0x04,     // Response: 4 bytes
            GetRawData = 0x05,     // Response: 4 bytes
            GetStatus = 0x06,     // Response: 1 byte (?)
        }

        public enum BWEnumLoggingParameterMwd
        {
            StartDataAcquisition = 0x00,     // Response: 0: success, 4: already started
            StopDataAcquisition = 0x01,     // Response: 0: success, 4: already stopped
            SetParameters = 0x02,     // Request: 1 byte (sampling interval, 10 or 20 seconds)
            // Response: 0: success, 1: failed
            GetParameters = 0x03,     // Response: 1 byte (sampling interval, 10 or 20 seconds)
            GetData = 0x04,     // Response: 88 bytes (4 bytes x 22 data)
            GetRawData = 0x05,     // Response: 40 bytes (4 bytes x 10 data)
            GetStatus = 0x06,     // Response: 1 byte (0: rotating, 1: NR low incl, 2: NR high incl)
            EnterFastMode = 0x07,     // Request: MWD data acquisition 10 seconds
            EnterRegularMode = 0x08,    // Request: MWD data acquisition 30 seconds
        }

        public enum BWEnumLoggingParameterDirRes
        {
            WriteGravityCalibData = 0x02,//write gravity calibration data into memory
            ReadGravityCalibData = 0x03,// read gravity calibration data from memory

            GetAllData = 0x04,          // Request all data 
            GetDirResRawData = 0x05,    // Get resistivity raw data
            
            SetParameters = 0x07,       // Request: 1 byte (sampling interval, 10 or 20 seconds)
                                        // Response: 0: success, 1: failed
            GetParameters = 0x08,       // Response: 1 byte (sampling interval, 10 or 20 seconds)
        }

        public enum BWEnumLWDMasterParameter
        {
            StartMaster = 0x00,     // Request: 0 byte (set LWDMaster to be the master)
            StopMaster = 0x01,     // Request: 0 byte (set LWDMaster to be a slave, PC will be the master)
            SetRetryCount = 0x02,     // Request: 1 byte (retry count, 1 to 5)
            GetRetryCount = 0x03,     // Response: 1 byte: retry count
            SetToolInfo = 0x07,     // Request: 50 bytes (10 tools x 5 bytes: 1 toolID, 2 time interval 10 ms, 2 position)
            GetToolInfo = 0x08,     // Response: 50 bytes (10 tools x 5 bytes: 1 toolID, 2 time interval 10 ms, 2 position)
            SetMasterTimeDelay = 0x09,     // Request: 1 byte (time delay in seconds, to assert LWDMaster to be the master)
            GetMasterTimeDelay = 0x0A,     // Response: 1 byte (time delay in seconds, to assert LWDMaster to be the master)
            SetOnlineTool = 0x0B,          // Request: 33 bytes (Byte 1: number of tools, Byte 2-33: tools' address)
            GetOnlineTool = 0x0C,          // Response: 33 bytes (Byte 1: number of tools, Byte 2-33: tools' address)
        }

        public enum BWEnumLoggingParameterNearBitBatteryControl
        {
            StartStatusReport = 0x00,           // Response: 0 - seccess, 4 - repeated command
            StopStatusReport = 0x01,            // Response: 0 - seccess, 4 - repeated command
            SetStatusReportFrequency = 0x02,    // Request: 1 byte (report interval in seconds [1, 60])
            GetStatusReportFrequency = 0x03,    // Response: 1 byte (report interval in seconds [1, 60])
            GetAllData = 0x04,                  // Response: 24 bytes
                                                //struct{
                                                    //WORD wStatus;	            // B0: Res B1:Gam B2:SHP
                                                    //WORD wVoltage;	        // fVolt = wVoltage/100
                                                    //WORD wCurrent;	        // fCurrent = wCurrent/1000		
                                                    //WORD wPeakAmp;            // fPeakAmp = wPeakAmp/1000
                                                    //WORD wTotalAMPHour; 	    // = n/1000
                                                    //WORD wRemainAMPHour; 	    // = n/1000
                                                    //UINT nBatInstalledTime;	// Second
                                                    //UINT nBatOnTime;          // Seconds
                                                    //WORD wVibration;	        // =n/1000 unit g
                                                    //WORD wSleepCounter;       // WORD
                                                //}

        }

        public enum BWEnumLoggingParameterNearBitDSP
        {
            StartDataAcquisition = 0x00,        // Response: 0: success, 4: already started
            StopDataAcquisition = 0x01,         // Response: 0: success, 4: already stopped
            GetAllData = 0x04,                  // Response: 26 bytes (8 raw x 2, 2 comp x 4, 1 temp x 2)
            WriteAirHangData = 0x07,            // Request: 10 bytes (4 raw x 2, 1 temp, x 2)
                                                // Response: (0: success, 0x0f failed)
            ReadAirHangData = 0x08,             // Response: 10 bytes (4 raw x 2, 1 temp, x 2)
        }

        public enum BWEnumLoggingParameterNearBitDirGA
        {
            StartDataAcquisition = 0x00,        // Response: 0: success, 4: already started
            StopDataAcquisition = 0x01,         // Response: 0: success, 4: already stopped
            WriteCalibData = 0x02,              // Response: 0: success
            ReadCalibData = 0x03,               // Payload: 144 bytes (9 channels x 4 floating x 4 byte)
            GetAllData = 0x04,                  // Payload: 20 bytes (1 inc, 1 rpm, 8 (X0, ..., X7) x 2)
            GetRawData = 0x05,                  // Payload: 32 bytes (8 floating x 4 byte)
            GetCalcData = 0x06,                 // Payload: 32 bytes (8 floating x 4 byte)
            GetRealtimeInc = 0x07,              // Payload: 256 bytes ( 64 floating x 4 byte)
            GetRealtimeGtf = 0x08,              // Payload: 256 bytes ( 64 floating x 4 byte)
            GetRealtimeGam = 0x09,              // Payload: 256 bytes ( 128 int x 2 byte)
            SetSamplingDuration = 0x0A,         // Payload: 1 bytes (0=>8secs, 1=>16secs, ... , 5=>48secs) 
            GetSamplingDuration = 0x0B,         //
        }

        public enum BWEnumLoggingParameterNearBitShortHop
        {
            GetAllData = 0x04,                  // Response: 4 * 21 bytes
        }

        public enum BWEnumLoggingParameterPressureVibration
        {
            SetParameters = 0x02,               // Response: 4 * 25 bytes
            GetParameters = 0x03,               // Response: 4 * 25 bytes
            GetAllData = 0x04,                  // Response: 4 * 6 bytes
            GetRawData = 0x05,                  // Response: 4 * 5 bytes
        }

        // Resistivity, used return 32 integers, may be 33 integers now ( + temperature)
        public static int[] GetResistivityData(byte[] data)
        {
            if (data == null || data.Length == 0) return null;
            // data.Length must be a multiplier of 2, for it represents 2-byte integers
            System.Diagnostics.Debug.Assert(data.Length % 2 == 0);
            if (data.Length % 2 != 0) return null;

            //string h = BWNSUtility.Converter.BytesToHexString(data);

            int n = data.Length / 2;
            int[] dataRes = new int[n];
            for (int i = 0; i < n; i++)
            {
                //dataRes[i] = BWConverter.BytesToInt(data, 2 * i);
                dataRes[i] = BWConverter.BytesToUShort(data, 2 * i);
                //System.Diagnostics.Debug.WriteLine(dataRes[i]);
            }

            return dataRes;
        }

        # region not used
        //public static int[] GetResistivityDataReverse(byte[] data)
        //{
        //    if (data == null || data.Length == 0) return null;
        //    // data.Length must be a multiplier of 2, for it represents 2-byte integers
        //    System.Diagnostics.Debug.Assert(data.Length % 2 == 0);
        //    if (data.Length % 2 != 0) return null;

        //    //string h = BWNSUtility.Converter.BytesToHexString(data);

        //    int n = data.Length / 2;
        //    int[] dataRes = new int[n];
        //    for (int i = 0; i < n; i++)
        //    {
        //        //dataRes[i] = Converter.BytesToInt(data, 2 * i);
        //        dataRes[i] = BWConverter.BytesToShortReverse(data, 2 * i);
        //    }

        //    return dataRes;
        //}
        //public static int[] GetResistivityDataInt(byte[] data)
        //{
        //    if (data == null || data.Length == 0) return null;
        //    // data.Length must be a multiplier of 4, for it represents 2-byte integers
        //    System.Diagnostics.Debug.Assert(data.Length % 4 == 0);
        //    if (data.Length % 4 != 0) return null;

        //    int n = data.Length / 4;
        //    int[] dataRes = new int[n];
        //    for (int i = 0; i < n; i++)
        //    {
        //        dataRes[i] = BWConverter.BytesToInt(data, 4 * i);
        //    }

        //    return dataRes;
        //}
        //public static int[] GetResistivityDataIntReverse(byte[] data)
        //{
        //    if (data == null || data.Length == 0) return null;
        //    // data.Length must be a multiplier of 4, for it represents 2-byte integers
        //    System.Diagnostics.Debug.Assert(data.Length % 4 == 0);
        //    if (data.Length % 4 != 0) return null;

        //    int n = data.Length / 4;
        //    int[] dataRes = new int[n];
        //    for (int i = 0; i < n; i++)
        //    {
        //        dataRes[i] = BWConverter.BytesToIntReverse(data, 4 * i);
        //    }

        //    return dataRes;
        //}
        //public static uint[] GetResistivityDataUInt(byte[] data)
        //{
        //    if (data == null || data.Length == 0) return null;
        //    // data.Length must be a multiplier of 4, for it represents 2-byte integers
        //    System.Diagnostics.Debug.Assert(data.Length % 4 == 0);
        //    if (data.Length % 4 != 0) return null;

        //    int n = data.Length / 4;
        //    uint[] dataRes = new uint[n];
        //    for (int i = 0; i < n; i++)
        //    {
        //        dataRes[i] = BWConverter.BytesToUInt(data, 4 * i);
        //    }

        //    return dataRes;
        //}
        //public static uint[] GetResistivityDataUIntReverse(byte[] data)
        //{
        //    if (data == null || data.Length == 0) return null;
        //    // data.Length must be a multiplier of 4, for it represents 2-byte integers
        //    System.Diagnostics.Debug.Assert(data.Length % 4 == 0);
        //    if (data.Length % 4 != 0) return null;

        //    int n = data.Length / 4;
        //    uint[] dataRes = new uint[n];
        //    for (int i = 0; i < n; i++)
        //    {
        //        dataRes[i] = BWConverter.BytesToUIntReverse(data, 4 * i);
        //    }

        //    return dataRes;
        //}
        ////public static DateTime GetDateTime(byte[] data)
        ////{
        ////    DateTime dateTime = new DateTime(1970, 1, 1);
        ////    if (data == null || data.Length == 0) return dateTime;
        ////    // data.Length must be larger than 6, first 2 bytes is useless, next 4 byte is seconds
        ////    System.Diagnostics.Debug.Assert(data.Length >= 6);
        ////    if (data.Length < 6) return dateTime;

        ////    int pos = 2;
        ////    int seconds = Converter.BytesToInt(data, pos);
        ////    if (seconds < 0) return dateTime;

        ////    dateTime = dateTime.AddSeconds(seconds);

        ////    return dateTime;
        ////}
        //public static void GetFMAttributes(byte[] data, ref int numTotalrecords, ref int numRecords, ref DateTime beginTime,
        //    ref DateTime endTime, ref int measPointer)
        //{
        //    if (data == null || data.Length < 16) return;

        //    int pos = 0;
        //    numTotalrecords = BWConverter.BytesToInt(data, pos);
        //    pos += 4;
        //    numRecords = data[pos] + data[pos + 1] * 256;
        //    pos += 2;
        //    int seconds = BWConverter.BytesToInt(data, pos);
        //    DateTime dateTime = new DateTime(1970, 1, 1);
        //    beginTime = dateTime.AddSeconds(seconds);
        //    pos += 4;
        //    seconds = BWConverter.BytesToInt(data, pos);
        //    endTime = dateTime.AddSeconds(seconds);
        //    pos += 4;
        //    measPointer = data[pos] + data[pos + 1] * 256;
        //}
        #endregion

        // Gamma
        public static float[] GetGammaData(byte[] data)
        {
            if (data == null || data.Length == 0) return null;
            // data.Length must be 4, for it represents a 4-byte floating number
            //System.Diagnostics.Debug.Assert(data.Length == 2);
            //if (data.Length != 2) return null;

            int n = data.Length / 4;
            float[] dataGa = new float[n];
            for (int i = 0; i < n; i++)
            {
                //dataGa[i] = BWConverter.BytesToInt(data, 2 * i);
                dataGa[i] = BWConverter.BytesToFloat(data, 4 * i);
            }

            return dataGa;
        }

        // Mwd: 22 floating numbers (4 bytes) = 88 bytes
        // for memory, only 11 floating numbers = 44 bytes
        public static float[] GetMwdData(byte[] data)
        {
            if (data == null || data.Length == 0) return null;
            // data.Length must be a multiplier of 4, for it represents 4-byte floating numbers
            System.Diagnostics.Debug.Assert(data.Length % 4 == 0);
            if (data.Length % 4 != 0) return null;

            int n = data.Length / 4;
            float[] dataMwd = new float[n];
            for (int i = 0; i < n; i++)
            {
                dataMwd[i] = BWConverter.BytesToFloat(data, 4 * i);
            }

            return dataMwd;
        }

        // BWRX: 64 floating numbers (4 bytes) = 256 bytes
        public static float[] GetBWRXData(byte[] data)
        {
            if (data == null || data.Length == 0) return null;
            // data.Length must be a multiplier of 4, for it represents 4-byte floating numbers
            System.Diagnostics.Debug.Assert(data.Length % 4 == 0);
            if (data.Length % 4 != 0) return null;

            int n = data.Length / 4;
            float[] dataBWRX = new float[n];
            for (int i = 0; i < n; i++)
            {
                dataBWRX[i] = BWConverter.BytesToFloat(data, 4 * i);
            }

            return dataBWRX;
        }
    }

    public class BWDiagnosticObject
    {
        public enum BWDiagnosticParameter
        {
            ResetProcessor = 0x00,      
            GetTemperature = 0x01,     // Response: 2 bytes
            GetVoltage = 0x02,     // Response: 10 bytes (2 +30V, 2 +3.3VD, 2 +5VD, 2 +5VA, 2 -5VA)
        }
    }

    public class BWBootloaderObject
    {
        public enum BWBootloaderParameter
        {
            GetChipFMWSectionSize = 0x00,     // Response: 4 bytes
            //EnterFMWUpgradeMode     = 0x01,     // Response: 0: success, 1: failed
            SetBoardInfo = 0x02,     // Request: 18 bytes (1 address, 1 PCB version, 16 serial #)
            // Response: 0: success, 1: failed
            SetFMWInfo = 0x03,     // Request: 6 bytes (4 FM file size, 2 CRC)
            // Response: 0: success, 1: failed
            WriteFMWFile = 0x04,     // Request: n bytes (4 pos, 2 size, 0-128 file data)
            // Response: 4 bytes position, -1 failed
        }
    }

    public class BWToolSpecificObject
    {
        public enum BWEnumMemoryParameter
        {
            Clear = 0x00,     // Request: 10 bytes (?)
            GetMemoryInfo = 0x01,     // Response: 8 bytes (4 total memory size, 4 memory been used)
            GetEntryTableItems = 0x02,     // Request: 3 bytes (2 start item index, 1 # of items, max = 20); 
            // Response: N bytes: (2 start item index, 1 # of returned items, 4th - Nth 8 bytes per item)
            GetFatTableItems = 0x03,     // Request: 3 bytes (2 start item index, 1 # of items, max = 40); 
            // Response: N bytes: (2 start item index, 1 # of returned items, 4th - Nth 4 bytes per item)
            GetToolData = 0x04,     // Request: 6 bytes (4 start address, 2 data size)
            // Response: N bytes (4 start address, 2 data size, 7th - Nth data)
            SetToolData = 0x05,     // Request: N bytes
        }

        public enum BWEnumPowerCommParameter
        {
            PowerOn = 0x00,                 // 
            PowerOff = 0x01,                //
            GetVoltageCurrent = 0x02,       // Response: 5 bytes (1 power on(1)/off(0), 2 voltage in 10 mV, 2 current in mA)
        }

        public enum BWEnumNearBitBatteryControlParameter
        {
            SetNBBoardSetting = 0x00,       // Request: 22 bytes
            GetNBBoardSetting = 0x01,       // Response: 22 bytes
                                            //typedef struct{
                                            //  WORD wCounterPowerOff;      // seconds, min 3600         
                                            //  WORD wCounterEnterSleep;    // seconds, min 30   
                                            //  WORD wVibDetectInt;         // seconds
                                            //  BYTE byBatterySwitch;       // Autooff
                                            //  BYTE byFirstOn;             // 1. Res 2.Gam 3. Both          
                                            //  WORD wCyclesDur;            // Default 60        
                                            //  WORD wResOnDur;             // Default 2      
                                            //  WORD wGammaOnDur;           // Default 30
                                            //  WORD wAmpHour;              // Default 10       
                                            //  BYTE byShorthopOnDur;       // seconds > 3          
                                            //  BYTE byReserve[5];   
                                            //}BAT_SETTING
            TurnOffSleepMode = 0x02,
            TurnOnSleepMode = 0x03,

            TurnOnBCMaster = 0x04,
            TurnOffBCMaster = 0x05,
        }

        // Power Comm, power true/false, voltage in mV, current in mA
        public static void GetPowerCommData(byte[] data, out bool power, out int voltage, out int current)
        {
            power = false;
            voltage = 0;
            current = 0;

            if (data == null || data.Length != 5) return;
            // data.Length must be 5

            power = (data[0] == 1) ? true : false;
            voltage = BWConverter.BytesToUShort(data, 1) * 10;
            current = BWConverter.BytesToUShort(data, 3);
        }
    }

    // tool and board address
    /* make changes both in table and code
    Tool	    Board	            Address	        Tool    CAN
    ============================================================
    All Tools	No board(Broadcast)	0x00 (00000000)	0x00	0x00
    Surface	    No board(Broadcast)	0x08 (00001000)	0x01	0x00
    Bootloader	All boards	        0x09 (00001001)	0x01	0x01
    Surface	    Drillers Display    0x0A (00001010)	0x01	0x02
    Surface	    Surface Box         0x0B (00001011)	0x01	0x03
    Surface	    USB Dongle          0x0D (00001101)	0x01	0x05
    Surface	    Computer	        0x0E (00001110)	0x01	0x06
    Surface	    FSKModem	        0x0F (00001111)	0x01	0x07
    MWD	        No board(Broadcast)	0x10 (00010000)	0x02	0x00
    MWD	        Memory1	            0x11 (00010001) 0x02	0x01
    MWD 	    MWD 	            0x13 (00010011) 0x02	0x03
    MWD         LWDMaster           0x14 (00010100) 0x02	0x04
    MWD	        Computer	        0x16 (00010110)	0x02	0x06
    MWD	        FSKModem	        0x17 (00010111)	0x02	0x07
    Resistivity	No board(Broadcast)	0x18 (00011000)	0x03	0x00
    Resistivity	Data Process    	0x19 (00011001)	0x03	0x01
    Resistivity	Signal Generator    0x1A (00011010)	0x03	0x02	
    Resistivity	Memory2             0x1B (00011011)	0x03	0x03	
    Resistivity	Computer	        0x1E (00011110)	0x03	0x06
    Resistivity	FSKModem	        0x1F (00011111)	0x03	0x07
    Gamma	    No board(Broadcast) 0x20 (00100000)	0x04	0x00	
    Gamma	    Gamma               0x21 (00100001)	0x04	0x01	
    Gamma	    Computer            0x26 (00100110)	0x04	0x06
    Gamma	    FSKModem            0x27 (00100111)	0x04	0x07
    BWRX        No board(Broadcast) 0x28 (00101000) 0x05    0x00
    BWRX	    Data Process        0x29 (00101001)	0x05	0x01
    BWRX	    Signal Generator    0x2A (00101010)	0x05	0x02	
    BWRX	    Memory2             0x2B (00101011)	0x05	0x03	
    BWRX	    Computer	        0x2E (00101110)	0x05	0x06
    BWRX	    FSKModem	        0x2F (00101111)	0x05	0x07
    BWDN	    No board(Broadcast) 0x30 (00110000)	0x06	0x00	
    BWDN	    Ultrasonic Caliper  0x31 (00110001)	0x06	0x01	
    BWDN	    Data Acquisition    0x32 (00110010)	0x06	0x02	
    BWDN	    Computer            0x36 (00110110)	0x06	0x06
    BWDN	    FSKModem            0x37 (00110111)	0x06	0x07
    BWNB	    No board(Broadcast) 0x38 (00111000)	0x07	0x00	
    BWNB	    Resistivity DAQ     0x39 (00111001)	0x07	0x01	
    BWNB	    Battery Control     0x3A (00111010)	0x07	0x02	
    BWNB	    Azimuthal Gamma     0x3B (00111010)	0x07	0x03	
    BWNB	    Shorthop TX         0x3C (00111010)	0x07	0x04	
    BWNB	    Shorthop RX         0x3D (00111010)	0x07	0x05	
    BWNB	    Computer            0x3E (00111110)	0x07	0x06
    BWNB	    FSKModem            0x3F (00111111)	0x07	0x07
    BWRS	    No board(Broadcast) 0x40 (01000000)	0x08	0x00	
    BWRS	    Control             0x41 (01000001)	0x08	0x01	
    BWRS	    Computer            0x46 (01000110)	0x08	0x06
    BWRS	    FSKModem            0x47 (01000111)	0x08	0x07
    BWPV        No board(Broadcast) 0x48 (01001000) 0x09    0x00
    BWPV        Press&Vib Measure   0x49 (01001001) 0x09    0x01
    BWPV        Computer            0x4E (01001110) 0x09    0x06
    BWPV        FSKModem            0x4F (01001111) 0x09    0x07
    */
    public enum BWEnumToolAddress
    {
        All             = 0x00,
        Surface         = 0x01,
        Bootloader      = 0x01,
        MWD             = 0x02,
        Resisitivity    = 0x03,
        Gamma           = 0x04,
        BWRX            = 0x05,
        BWDN            = 0x06,
        BWNB            = 0x07,
        BWRS            = 0x08,
        BWPV            = 0X09,
    }
    public enum BWEnumBoardAddress
    {
        NoBoard             = 0x00,
        AllBoards           = 0x01,
        Memory1             = 0x01,
        DataProcess         = 0x01,
        Gamma               = 0x01,
        NDUltrasonicCaliper = 0x01,
        RSControl           = 0x01,
        PressVib            = 0x01,

        DrillersDisplay     = 0x02,
        SignalGenerator     = 0x02,
        DNDataAcquisition   = 0x02,
        NBBatteryControl    = 0x02,

        SurfaceBox          = 0x03,
        MWD                 = 0x03,
        Memory2             = 0x03,
        NBAzimuthalGamma    = 0x03,

        LWDMaster           = 0x04,
        NBShorthopTX        = 0x04,

        USBDongle           = 0x05,
        NBShorthopRX        = 0x05,

        Computer            = 0x06,
        FSKModem            = 0x07,
    }

    public class BWToolBoardAddress
    {
        public static int numberOfToolBoards = 43;
        public static String[] GetToolBoardAddressDropDownList()
        {
            String[] ddl = new String[numberOfToolBoards];
            ddl[0] = "(0x00) All NoBoard";
            ddl[1] = "(0x08) Surface NoBoard";
            ddl[2] = "(0x09) Bootloader AllBoards";
            ddl[3] = "(0x0A) Surface DrillersDisplay";
            ddl[4] = "(0x0B) Surface SurfaceBox";
            ddl[5] = "(0x0D) Surface USBDongle";
            ddl[6] = "(0x0E) Surface Computer";
            ddl[7] = "(0x0F) Surface FSKModem";
            ddl[8] = "(0x10) MWD NoBoard";
            ddl[9] = "(0x11) MWD Memory";
            ddl[10] = "(0x13) MWD MWD";
            ddl[11] = "(0x14) MWD LWDMaster";
            ddl[12] = "(0x17) MWD FSKModem";
            ddl[13] = "(0x18) Resistivity NoBoard";
            ddl[14] = "(0x19) Resistivity DataProcess";
            ddl[15] = "(0x1A) Resistivity SignalGenerator";
            ddl[16] = "(0x1B) Resistivity Memory";
            ddl[17] = "(0x1F) Resistivity FSKModem";
            ddl[18] = "(0x20) Gamma NoBoard";
            ddl[19] = "(0x21) Gamma Gamma";
            ddl[20] = "(0x27) Gamma FSKModem";
            ddl[21] = "(0x28) BWRX NoBoard";
            ddl[22] = "(0x29) BWRX DataProcess";
            ddl[23] = "(0x2A) BWRX SignalGenerator";
            ddl[24] = "(0x2B) BWRX Memory2";
            ddl[25] = "(0x2F) BWRX FSKModem";
            ddl[26] = "(0x30) BWDN NoBoard";
            ddl[27] = "(0x31) BWDN UltrasonicCaliper";
            ddl[28] = "(0x32) BWDN DataProcess";
            ddl[29] = "(0x37) BWDN FSKModem";
            ddl[30] = "(0x38) BWNB NoBoard";
            ddl[31] = "(0x39) BWNB DataProcess";
            ddl[32] = "(0x3A) BWNB BatteryControl";
            ddl[33] = "(0x3B) BWNB AziGamma";
            ddl[34] = "(0x3C) BWNB ShorthopTX";
            ddl[35] = "(0x3D) BWNB ShorthopRX";
            ddl[36] = "(0x3F) BWNB FSKModem";
            ddl[37] = "(0x40) BWRS NoBoard";
            ddl[38] = "(0x41) BWRS Control";
            ddl[39] = "(0x47) BWRS FSKModem";
            ddl[40] = "(0x48) BWPV NoBoard";
            ddl[41] = "(0x49) BWPV PressVib";
            ddl[42] = "(0x4F) BWPV FSKModem";

            return ddl;
        }
        public static byte GetToolBoardAddress(int index)
        {
            switch (index)
            {
                case 0: return 0x00;
                case 1: return 0x08;
                case 2: return 0x09;
                case 3: return 0x0A;
                case 4: return 0x0B;
                case 5: return 0x0D;
                case 6: return 0x0E;
                case 7: return 0x0F;
                case 8: return 0x10;
                case 9: return 0x11;
                case 10: return 0x13;
                case 11: return 0x14;
                case 12: return 0x17;
                case 13: return 0x18;
                case 14: return 0x19;
                case 15: return 0x1A;
                case 16: return 0x1B;
                case 17: return 0x1F;
                case 18: return 0x20;
                case 19: return 0x21;
                case 20: return 0x27;
                case 21: return 0x28;
                case 22: return 0x29;
                case 23: return 0x2A;
                case 24: return 0x2B;
                case 25: return 0x2F;
                case 26: return 0x30;
                case 27: return 0x31;
                case 28: return 0x32;
                case 29: return 0x37;
                case 30: return 0x38;
                case 31: return 0x39;
                case 32: return 0x3A;
                case 33: return 0x3B;
                case 34: return 0x3C;
                case 35: return 0x3D;
                case 36: return 0x3F;
                case 37: return 0x40;
                case 38: return 0x41;
                case 39: return 0x47;
                case 40: return 0x48;
                case 41: return 0x49;
                case 42: return 0x4F;

                default: return 0x00;
            }
        }

        public static int numberOfUpgradableToolBoards = 30;
        public static String[] GetUpgradableToolBoardAddressDropDownList()
        {   // used for bootloader
            String[] ddl = new String[numberOfUpgradableToolBoards];
            ddl[0] = "(0x0A) Drillers Display";
            ddl[1] = "(0x0B) Surface Box";
            ddl[2] = "(0x0D) USB Dongle";
            ddl[3] = "(0x11) MWD Memory";
            ddl[4] = "(0x13) MWD MWD";
            ddl[5] = "(0x14) MWD LWDMaster";
            ddl[6] = "(0x17) MWD FSKModem";
            ddl[7] = "(0x19) Resistivity DataProcess";
            ddl[8] = "(0x1A) Resistivity SignalGenerator";
            ddl[9] = "(0x1B) Resistivity Memory";
            ddl[10] = "(0x1F) Resistivity FSKModem";
            ddl[11] = "(0x21) Gamma Gamma";
            ddl[12] = "(0x27) Gamma FSKModem";
            ddl[13] = "(0x29) BWRX DataProcess";
            ddl[14] = "(0x2A) BWRX SignalGenerator";
            ddl[15] = "(0x2B) BWRX Memory2";
            ddl[16] = "(0x2F) BWRX FSKModem";
            ddl[17] = "(0x31) BWDN UltrasonicCaliper";
            ddl[18] = "(0x32) BWDN DataProcess";
            ddl[19] = "(0x37) BWDN FSKModem";
            ddl[20] = "(0x39) BWNB DataProcess";
            ddl[21] = "(0x3A) BWNB BatteryControl";
            ddl[22] = "(0x3B) BWNB AziGamma";
            ddl[23] = "(0x3C) BWNB ShorthopTX";
            ddl[24] = "(0x3D) BWNB ShorthopRX";
            ddl[25] = "(0x3F) BWNB FSKModem";
            ddl[26] = "(0x41) BWRS Control";
            ddl[27] = "(0x47) BWRS FSKModem";
            ddl[28] = "(0x49) BWPV PressVib";
            ddl[29] = "(0x4F) BWPV FSKModem";

            return ddl;
        }
        public static byte GetUpgradableToolBoardAddress(int index)
        {
            switch (index)
            {
                case 0: return 0x0A;
                case 1: return 0x0B;
                case 2: return 0x0D;
                case 3: return 0x11;
                case 4: return 0x13;
                case 5: return 0x14;
                case 6: return 0x17;
                case 7: return 0x19;
                case 8: return 0x1A;
                case 9: return 0x1B;
                case 10: return 0x1F;
                case 11: return 0x21;
                case 12: return 0x27;
                case 13: return 0x29;
                case 14: return 0x2A;
                case 15: return 0x2B;
                case 16: return 0x2F;
                case 17: return 0x31;
                case 18: return 0x32;
                case 19: return 0x37;
                case 20: return 0x39;
                case 21: return 0x3A;
                case 22: return 0x3B;
                case 23: return 0x3C;
                case 24: return 0x3D;
                case 25: return 0x3F;
                case 26: return 0x41;
                case 27: return 0x47;
                case 28: return 0x49;
                case 29: return 0x4F;

                default: return 0x11;
            }
        }
        public static byte GetToolBoardAddress(BWEnumToolAddress toolAddr, BWEnumBoardAddress boardAddr)
        {
            BWToolBoardAddress a = new BWToolBoardAddress(toolAddr, boardAddr);
            return a.Address;
        }

        // 8
        public static int numberOfLWDTools = 9;
        public static String[] GetLWDToolAddressDropDownList()
        {
            String[] ddl = new String[numberOfLWDTools];
            ddl[0] = "(0x0E) Surface";
            ddl[1] = "(0x13) MWD";
            ddl[2] = "(0x19) Resistivity";
            ddl[3] = "(0x21) Gamma";
            ddl[4] = "(0x29) BWRX";
            ddl[5] = "(0x32) BWDN";
            ddl[6] = "(0x3A) BWNB";
            ddl[7] = "(0x41) BWRS";
            ddl[8] = "(0x49) BWPV";

            return ddl;
        }
        public static byte GetLWDToolAddress(int index)
        {
            switch (index)
            {
                case 0: return 0x0E;
                case 1: return 0x13;
                case 2: return 0x19;
                case 3: return 0x27;
                case 4: return 0x29;
                case 5: return 0x32;
                case 6: return 0x3A;
                case 7: return 0x41;
                case 8: return 0x49;

                default: return 0x0E;
            }
        }

        private const int numberOfBits = 8;
        private BitArray address;

        public BWEnumToolAddress ToolAddress
        {
            get
            {
                int addr = BWBitArray.GetBitsValue(address, 0, 5);
                return (BWEnumToolAddress)addr;
            }

            set
            {
                BWBitArray.SetBitsValue(address, 0, 5, (int)value);
            }
        }
        public String ToolAddressName
        {
            get
            {
                int addr = BWBitArray.GetBitsValue(address, 0, 8);
                switch (addr)
                {
                    case 0x00: return "All";
                    case 0x08: return "Surface";
                    case 0x09: return "Bootloader";
                    case 0x0A: return "Surface";
                    case 0x0B: return "Surface";
                    case 0x0D: return "Surface";
                    case 0x0E: return "Surface";
                    case 0x0F: return "Surface";
                    case 0x10: return "MWD";
                    case 0x11: return "MWD";
                    case 0x13: return "MWD";
                    case 0x14: return "MWD";
                    case 0x17: return "MWD";
                    case 0x18: return "Resistivity";
                    case 0x19: return "Resistivity";
                    case 0x1A: return "Resistivity";
                    case 0x1B: return "Resistivity";
                    case 0x1F: return "Resistivity";
                    case 0x20: return "Gamma";
                    case 0x21: return "Gamma";
                    case 0x27: return "Gamma";
                    case 0x28: return "BWRX";
                    case 0x29: return "BWRX";
                    case 0x2A: return "BWRX";
                    case 0x2B: return "BWRX";
                    case 0x2F: return "BWRX";
                    case 0x30: return "BWDN";
                    case 0x31: return "BWDN";
                    case 0x32: return "BWDN";
                    case 0x37: return "BWDN";
                    case 0x38: return "BWNB";
                    case 0x39: return "BWNB";
                    case 0x3A: return "BWNB";
                    case 0x3B: return "BWNB";
                    case 0x3C: return "BWNB";
                    case 0x3D: return "BWNB";
                    case 0x3F: return "BWNB";
                    case 0x40: return "BWRS";
                    case 0x41: return "BWRS";
                    case 0x47: return "BWRS";
                    case 0x48: return "BWPV";
                    case 0x49: return "BWPV";
                    case 0x4F: return "BWPV";
                }
                return "All";
            }
        }
        public BWEnumBoardAddress BoardAddress
        {
            get
            {
                int addr = BWBitArray.GetBitsValue(address, 0, 8);
                switch (addr)
                {
                    case 0x00: return BWEnumBoardAddress.NoBoard;
                    case 0x08: return BWEnumBoardAddress.NoBoard;
                    case 0x09: return BWEnumBoardAddress.AllBoards;
                    case 0x0A: return BWEnumBoardAddress.DrillersDisplay;
                    case 0x0B: return BWEnumBoardAddress.SurfaceBox;
                    case 0x0D: return BWEnumBoardAddress.USBDongle;
                    case 0x0E: return BWEnumBoardAddress.Computer;
                    case 0x0F: return BWEnumBoardAddress.FSKModem;
                    case 0x10: return BWEnumBoardAddress.NoBoard;
                    case 0x11: return BWEnumBoardAddress.Memory1;
                    case 0x13: return BWEnumBoardAddress.MWD;
                    case 0x14: return BWEnumBoardAddress.LWDMaster;
                    case 0x17: return BWEnumBoardAddress.FSKModem;
                    case 0x18: return BWEnumBoardAddress.NoBoard;
                    case 0x19: return BWEnumBoardAddress.DataProcess;
                    case 0x1A: return BWEnumBoardAddress.SignalGenerator;
                    case 0x1B: return BWEnumBoardAddress.Memory2;
                    case 0x1F: return BWEnumBoardAddress.FSKModem;
                    case 0x20: return BWEnumBoardAddress.NoBoard;
                    case 0x21: return BWEnumBoardAddress.Gamma;
                    case 0x27: return BWEnumBoardAddress.FSKModem;
                    case 0x28: return BWEnumBoardAddress.NoBoard;
                    case 0x29: return BWEnumBoardAddress.DataProcess;
                    case 0x2A: return BWEnumBoardAddress.SignalGenerator;
                    case 0x2B: return BWEnumBoardAddress.Memory2;
                    case 0x2F: return BWEnumBoardAddress.FSKModem;
                    case 0x30: return BWEnumBoardAddress.NoBoard;
                    case 0x31: return BWEnumBoardAddress.NDUltrasonicCaliper;
                    case 0x32: return BWEnumBoardAddress.DataProcess;
                    case 0x37: return BWEnumBoardAddress.FSKModem;
                    case 0x38: return BWEnumBoardAddress.NoBoard;
                    case 0x39: return BWEnumBoardAddress.DataProcess;
                    case 0x3A: return BWEnumBoardAddress.NBBatteryControl;
                    case 0x3B: return BWEnumBoardAddress.NBAzimuthalGamma;
                    case 0x3C: return BWEnumBoardAddress.NBShorthopTX;
                    case 0x3D: return BWEnumBoardAddress.NBShorthopRX;
                    case 0x3F: return BWEnumBoardAddress.FSKModem;
                    case 0x40: return BWEnumBoardAddress.NoBoard;
                    case 0x41: return BWEnumBoardAddress.RSControl;
                    case 0x47: return BWEnumBoardAddress.FSKModem;
                    case 0x48: return BWEnumBoardAddress.NoBoard;
                    case 0x49: return BWEnumBoardAddress.PressVib;
                    case 0x4F: return BWEnumBoardAddress.FSKModem;
                }
                return BWEnumBoardAddress.NoBoard;
            }

            set
            {
                BWBitArray.SetBitsValue(address, 5, 3, (int)value);
            }
        }
        public String BoardAddressName
        {
            get
            {
                int addr = BWBitArray.GetBitsValue(address, 0, 8);
                switch (addr)
                {
                    case 0x00: return "NoBoard";
                    case 0x08: return "NoBoard";
                    case 0x09: return "AllBoards";
                    case 0x0A: return "DrillersDisplay";
                    case 0x0B: return "SurfaceBox";
                    case 0x0D: return "USBDongle";
                    case 0x0E: return "Computer";
                    case 0x0F: return "FSKModem";
                    case 0x10: return "NoBoard";
                    case 0x11: return "Memory1";
                    case 0x13: return "MWD";
                    case 0x14: return "LWDMaster";
                    case 0x17: return "FSKModem";
                    case 0x18: return "NoBoard";
                    case 0x19: return "DataProcess";
                    case 0x1A: return "SignalGenerator";
                    case 0x1B: return "Memory2";
                    case 0x1F: return "FSKModem";
                    case 0x20: return "NoBoard";
                    case 0x21: return "Gamma";
                    case 0x27: return "FSKModem";
                    case 0x28: return "NoBoard";
                    case 0x29: return "DataProcess";
                    case 0x2A: return "SignalGenerator";
                    case 0x2B: return "Memory2";
                    case 0x2F: return "FSKModem";
                    case 0x30: return "NoBoard";
                    case 0x31: return "UltrasonicCaliper";
                    case 0x32: return "DataProcess";
                    case 0x37: return "FSKModem";
                    case 0x38: return "NoBoard";
                    case 0x39: return "DataProcess";
                    case 0x3A: return "BatteryControl";
                    case 0x3B: return "AziGamma";
                    case 0x3C: return "ShorthopTX";
                    case 0x3D: return "ShorthopRX";
                    case 0x3F: return "FSKModem";
                    case 0x40: return "NoBoard";
                    case 0x41: return "Control";
                    case 0x47: return "FSKModem";
                    case 0x48: return "NoBoard";
                    case 0x49: return "PressVib";
                    case 0x4F: return "FSKModem";
                }
                return "NoBoard";
            }
        }
        public byte Address
        {
            get
            {
                int addr = BWBitArray.GetBitsValue(address, 0, 8);
                return (byte)addr;
            }

            set
            {
                BWBitArray.SetBitsValue(address, 0, 8, (int)value);
            }
        }

        public BWToolBoardAddress()
        {
            address = new BitArray(numberOfBits);
            ToolAddress = BWEnumToolAddress.All;
            BoardAddress = BWEnumBoardAddress.NoBoard;
        }
        public BWToolBoardAddress(BWEnumToolAddress toolAddr, BWEnumBoardAddress boardAddr)
        {
            address = new BitArray(numberOfBits);
            ToolAddress = toolAddr;
            BoardAddress = boardAddr;
        }
        public BWToolBoardAddress(byte b)
        {
            address = new BitArray(numberOfBits);
            BWBitArray.SetBitsValue(address, 0, 8, b);
        }
    }

    // others
    public static class BWBitArray
    {
        public static int GetBitsValue(BitArray bitArray, int start, int count)
        {
            if (bitArray == null || bitArray.Count == 0) return 0;
            if (start < 0 || start + count > bitArray.Count) return 0;
            if (count <= 0 || count > 32) return 0;

            int value = 0;
            int multiplier = 1;
            for (int i = start + count - 1; i >= start; i--)
            {
                if (bitArray.Get(i) == true)
                {
                    value += multiplier;
                }
                multiplier *= 2;
            }

            return value;
        }
        public static void SetBitsValue(BitArray bitArray, int start, int count, BitArray inBitArray)
        {
            if (bitArray == null || bitArray.Count == 0) return;
            if (start < 0 || start + count >= bitArray.Count) return;
            if (count <= 0 || count > 32) return;
            if (inBitArray == null || inBitArray.Count < count) return;

            for (int i = 0; i < count; i++)
            {
                bitArray.Set(start + i, inBitArray.Get(i));
            }
        }
        public static void SetBitsValue(BitArray bitArray, int start, int count, int value)
        {
            if (bitArray == null || bitArray.Count == 0) return;
            if (start < 0 || start + count > bitArray.Count) return;
            if (count <= 0 || count > 32) return;

            int multiplier = 1;
            for (int i = start + count - 1; i >= start; i--)
            {
                bitArray.Set(i, (value & multiplier) == multiplier);
                multiplier *= 2;
            }
        }
    }

    public class Crc16
    {
        const ushort polynomial = 0xA001;
        ushort[] table = new ushort[256];

        public ushort ComputeChecksum(byte[] bytes)
        {
            ushort crc = 0;
            for (int i = 0; i < bytes.Length; ++i)
            {
                byte index = (byte)(crc ^ bytes[i]);
                crc = (ushort)((crc >> 8) ^ table[index]);
            }
            return crc;
        }

        public byte[] ComputeChecksumBytes(byte[] bytes)
        {
            //ushort crc = ComputeChecksum(bytes);
            ushort crc = (ushort)ComputeChecksum(bytes, bytes.Length, 0);
            return BitConverter.GetBytes(crc);
        }

        public Crc16()
        {
            ushort value;
            ushort temp;
            for (ushort i = 0; i < table.Length; ++i)
            {
                value = 0;
                temp = i;
                for (byte j = 0; j < 8; ++j)
                {
                    if (((value ^ temp) & 0x0001) != 0)
                    {
                        value = (ushort)((value >> 1) ^ polynomial);
                    }
                    else
                    {
                        value >>= 1;
                    }
                    temp >>= 1;
                }
                table[i] = value;
            }
        }

        int[] crc16LUT = {
            0x0000, 0x1021, 0x2042, 0x3063, 0x4084, 0x50A5, 0x60C6, 0x70E7,
            0x8108, 0x9129, 0xA14A, 0xB16B, 0xC18C, 0xD1AD, 0xE1CE, 0xF1EF,
            0x1231, 0x0210, 0x3273, 0x2252, 0x52B5, 0x4294, 0x72F7, 0x62D6,
            0x9339, 0x8318, 0xB37B, 0xA35A, 0xD3BD, 0xC39C, 0xF3FF, 0xE3DE,
            0x2462, 0x3443, 0x0420, 0x1401, 0x64E6, 0x74C7, 0x44A4, 0x5485,
            0xA56A, 0xB54B, 0x8528, 0x9509, 0xE5EE, 0xF5CF, 0xC5AC, 0xD58D,
            0x3653, 0x2672, 0x1611, 0x0630, 0x76D7, 0x66F6, 0x5695, 0x46B4,
            0xB75B, 0xA77A, 0x9719, 0x8738, 0xF7DF, 0xE7FE, 0xD79D, 0xC7BC,
            0x48C4, 0x58E5, 0x6886, 0x78A7, 0x0840, 0x1861, 0x2802, 0x3823,
            0xC9CC, 0xD9ED, 0xE98E, 0xF9AF, 0x8948, 0x9969, 0xA90A, 0xB92B,
            0x5AF5, 0x4AD4, 0x7AB7, 0x6A96, 0x1A71, 0x0A50, 0x3A33, 0x2A12,
            0xDBFD, 0xCBDC, 0xFBBF, 0xEB9E, 0x9B79, 0x8B58, 0xBB3B, 0xAB1A,
            0x6CA6, 0x7C87, 0x4CE4, 0x5CC5, 0x2C22, 0x3C03, 0x0C60, 0x1C41,
            0xEDAE, 0xFD8F, 0xCDEC, 0xDDCD, 0xAD2A, 0xBD0B, 0x8D68, 0x9D49,
            0x7E97, 0x6EB6, 0x5ED5, 0x4EF4, 0x3E13, 0x2E32, 0x1E51, 0x0E70,
            0xFF9F, 0xEFBE, 0xDFDD, 0xCFFC, 0xBF1B, 0xAF3A, 0x9F59, 0x8F78,
            0x9188, 0x81A9, 0xB1CA, 0xA1EB, 0xD10C, 0xC12D, 0xF14E, 0xE16F,
            0x1080, 0x00A1, 0x30C2, 0x20E3, 0x5004, 0x4025, 0x7046, 0x6067,
            0x83B9, 0x9398, 0xA3FB, 0xB3DA, 0xC33D, 0xD31C, 0xE37F, 0xF35E,
            0x02B1, 0x1290, 0x22F3, 0x32D2, 0x4235, 0x5214, 0x6277, 0x7256,
            0xB5EA, 0xA5CB, 0x95A8, 0x8589, 0xF56E, 0xE54F, 0xD52C, 0xC50D,
            0x34E2, 0x24C3, 0x14A0, 0x0481, 0x7466, 0x6447, 0x5424, 0x4405,
            0xA7DB, 0xB7FA, 0x8799, 0x97B8, 0xE75F, 0xF77E, 0xC71D, 0xD73C,
            0x26D3, 0x36F2, 0x0691, 0x16B0, 0x6657, 0x7676, 0x4615, 0x5634,
            0xD94C, 0xC96D, 0xF90E, 0xE92F, 0x99C8, 0x89E9, 0xB98A, 0xA9AB,
            0x5844, 0x4865, 0x7806, 0x6827, 0x18C0, 0x08E1, 0x3882, 0x28A3,
            0xCB7D, 0xDB5C, 0xEB3F, 0xFB1E, 0x8BF9, 0x9BD8, 0xABBB, 0xBB9A,
            0x4A75, 0x5A54, 0x6A37, 0x7A16, 0x0AF1, 0x1AD0, 0x2AB3, 0x3A92,
            0xFD2E, 0xED0F, 0xDD6C, 0xCD4D, 0xBDAA, 0xAD8B, 0x9DE8, 0x8DC9,
            0x7C26, 0x6C07, 0x5C64, 0x4C45, 0x3CA2, 0x2C83, 0x1CE0, 0x0CC1,
            0xEF1F, 0xFF3E, 0xCF5D, 0xDF7C, 0xAF9B, 0xBFBA, 0x8FD9, 0x9FF8,
            0x6E17, 0x7E36, 0x4E55, 0x5E74, 0x2E93, 0x3EB2, 0x0ED1, 0x1EF0
        }; // crc16LUT

        int ComputeChecksum(byte[] pData, int byLen, int wReg)
        {
            int i;

            wReg = 0xFFFF;
            for (i = 0; i < byLen; i++)
            {
                //crcReg = (crcReg << 8) ^ crc16LUT[((BYTE)(crcReg >> 8)) ^ crcData[i]];
                wReg = (wReg >> 8) ^ crc16LUT[((byte)(wReg & 0xff)) ^ pData[i]];
            }
            return wReg;

        }
    }
}