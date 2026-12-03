using System;
using System.Collections.Generic;
using System.Text;
using System.Management;

namespace BWNSProtocol
{
    public class BWCommunicationHelper : IDisposable
    {
        private ManagementEventWatcher watcher;
        private String message;
        private BWCommunicationObject commObj;

        public BWCommunicationHelper(BWCommunicationObject commObj_in)
        {
            commObj = commObj_in;

            try
            {
                WqlEventQuery weqQuery = new WqlEventQuery();
                weqQuery.EventClassName = "__InstanceOperationEvent";
                weqQuery.WithinInterval = new TimeSpan(0, 0, 1);
                weqQuery.Condition = @"TargetInstance ISA 'Win32_USBControllerDevice'";

                ManagementScope msScope = new ManagementScope("root\\CIMV2");
                msScope.Options.EnablePrivileges = true;
                watcher = new ManagementEventWatcher(msScope, weqQuery);
                watcher.EventArrived += new EventArrivedEventHandler(watcher_EventArrived);
            }
            catch (Exception ex)
            {
                message = ex.Message;
            }
        }

        public void HandlePortClosedAccidently()
        {
            if (commObj == null) return;

            try
            {
                commObj.Close();
                System.Threading.Thread.Sleep(100);
                commObj.Open();
            }
            catch (Exception ex)
            {
                message = ex.Message;
            }
        }

        public void StartWatcher()
        {
            if (watcher != null)
            {
                watcher.Start();
            }
        }

        public void StopWatcher()
        {
            if (watcher != null)
            {
                watcher.Stop();
            }
        }

        public String GetLastMessage()
        {
            String lastError = message;
            message = String.Empty;
            return lastError;
        }

        private void watcher_EventArrived(object sender, EventArrivedEventArgs e)
        {
            bool bUSBEvent = false;

            foreach (PropertyData pdData in e.NewEvent.Properties)
            {
                ManagementBaseObject mbo = (ManagementBaseObject)pdData.Value;
                if (mbo != null)
                {
                    foreach (PropertyData pdDataSub in mbo.Properties)
                    {
                        String name = pdDataSub.Name;
                        String value = (String)pdDataSub.Value;
                        if (value == null) continue;

                        System.Diagnostics.Debug.WriteLine("Name: " + name + ", Value: " + value);

                        //if (pdDataSub.Value.ToString().IndexOf("USB") >= 0)
                        if (pdDataSub.Value.ToString().IndexOf(@"USB\\VID_03EB&PID_5188") >= 0)  // bitswave USBCAN
                        {
                            bUSBEvent = true;
                        }
                    }

                    foreach (PropertyData pdDataSub in mbo.SystemProperties)
                    {
                        String name = pdDataSub.Name;
                        object value = pdDataSub.Value;
                        //if (value == null) continue;

                        System.Diagnostics.Debug.WriteLine("Name: " + name + ", Value: " + value);
                    }

                    if (bUSBEvent)
                    {
                        if (e.NewEvent.ClassPath.ClassName == "__InstanceCreationEvent")
                        {
                            message = "USB was plugged in";
                            onPlugIn();
                        }
                        else if (e.NewEvent.ClassPath.ClassName == "__InstanceDeletionEvent")
                        {
                            message = "USB was plugged out";
                            onPlugOut();
                        }
                    }
                }

                //ManagementObjectSearcher searcher = new ManagementObjectSearcher("root\\CIMV2", "SELECT * FROM Win32_DiskDrive");  

                //foreach (ManagementObject queryObj in searcher.Get()) 
                //{
                //    Console.WriteLine("-----------------------------------"); 
                //    Console.WriteLine("Win32_DiskDrive instance");
                //    Console.WriteLine("-----------------------------------");
                //    Console.WriteLine("Name:          {0}", queryObj["Name"]);
                //    Console.WriteLine("Caption:       {0}", queryObj["Caption"]);
                //    Console.WriteLine("InterfaceType: {0}", queryObj["InterfaceType"]);
                //    Console.WriteLine("MediaLoaded:   {0}", queryObj["MediaLoaded"]);
                //}

            }

            //Console.ReadLine();
        }

        private void onPlugIn()
        {
            if (commObj != null)
            {
                try
                {
                    commObj.Close();
                    System.Threading.Thread.Sleep(100);
                    commObj.Open();
                }
                catch (Exception ex)
                {
                    message = ex.Message;
                }
            }
        }

        private void onPlugOut()
        {
            if (commObj != null)
            {
                try
                {
                    System.Media.SystemSounds.Beep.Play();

                    commObj.Close();
                }
                catch (Exception ex)
                {
                    message = ex.Message;
                }
            }
        }

        public void Dispose()
        {
            if (watcher != null)
            {
                try
                {
                    watcher.Stop();
                    watcher.Dispose();
                }
                catch (Exception ex)
                {
                    message = ex.Message;
                }
            }
        }
    }
}
