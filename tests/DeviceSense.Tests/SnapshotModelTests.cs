using DeviceSense.Core.Models;
using DeviceSense.Core.Models.Peripherals;
using DeviceSense.Core.Models.Software;
using Xunit;

namespace DeviceSense.Tests;

public class SnapshotModelTests
{
    [Fact]
    public void SystemSnapshot_CarriesPeripheralsAndSoftwareInventory()
    {
        var snapshot = new SystemSnapshot
        {
            Peripherals = new PeripheralsInfo
            {
                Devices = { new PeripheralDevice { Name = "USB Mouse", ConnectionType = "USB", Status = "OK" } }
            },
            Software = new SoftwareInventoryInfo
            {
                InstalledApps = { new InstalledApp { Name = "Visual Studio Code", SizeMB = 380 } }
            }
        };

        Assert.Equal(1, snapshot.Peripherals!.ConnectedUsbCount);
        Assert.Equal(1, snapshot.Software!.TotalApps);
    }
}
