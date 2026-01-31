# GlowNote

## Raspberry Pi server setup

```bash
# upgrade the system
sudo apt update && sudo apt upgrade
sudo apt autoremove --purge
# install dotnet runtime
wget https://dot.net/v1/dotnet-install.sh -O dotnet-install.sh
sudo chmod +x ./dotnet-install.sh
./dotnet-install.sh --version latest --runtime aspnetcore
# install mosquitto MQTT broker
sudo apt install -y mosquitto mosquitto-clients
# make mosquito a service
sudo systemctl enable mosquitto.service
```

## Raspberry Pi Zero 2W client setup

[Online procedure](https://osoyoo.com/2025/06/04/3-5spibookworm/)

> WARNING: Works on raspios BOOKWORM only!!

### Update system and install dependencies

```bash
sudo apt update && sudo apt upgrade
sudo apt install vim
sudo apt install libraspberrypi-dev
sudo apt install libraspberrypi0
sudo ldconfig
sudo apt install cmake -y
sudo wget https://osoyoo.com/driver/osoyoo35b.zip
sudo unzip ./osoyoo35b.zip
sudo cp osoyoo35b.dtbo /boot/overlays/
sudo wget https://osoyoo.com/driver/Rpi-fbcp.zip
sudo unzip ./Rpi-fbcp.zip
cd rpi-fbcp/
sudo rm -rf build
sudo mkdir build
cd build
sudo cmake ..
sudo make -j4
sudo install fbcp /usr/local/bin/fbcp
sudo vim /boot/firmware/config.txt
```

### Comment out the 2 lines in config.txt if they exist

```
# Enable DRM VC4 V3D driver
dtoverlay=vc4-kms-v3d
max_framebuffers=2
```

### Add the following lines at the end of the file:

```
dtparam=spi=on 
dtoverlay=osoyoo35b:speed=20000000 
hdmi_force_hotplug=1 
max_usb_current=1 
hdmi_group=2 
hdmi_mode=1 
hdmi_mode=87 
hdmi_cvt 480 320 60 6 0 0 0 
hdmi_drive=2 
display_rotate=2
```

### Set Auto-start startx and fbcp

```bash
sudo vim ~/.bash_profile
```

And add the following lines at the end of the file:

```bash
if [ "$(cat /proc/device-tree/model | cut -d ' ' -f 3)" = "5" ]; then
    # rpi 5B configuration
    export FRAMEBUFFER=/dev/fb1
    startx  2> /tmp/xorg_errors
else
    # Non-pi5 configuration
    export FRAMEBUFFER=/dev/fb0
    fbcp &
    startx  2> /tmp/xorg_errors
fi
```

### Open the “99-fbturbo.~” file, if it exists, you need to check fb is “fb0”

```bash
sudo vim /usr/share/X11/xorg.conf.d/99-fbturbo.~
```

Add the following code in “99-fbturbo.~” file:

```
Section "Device"
Identifier      "Allwinner A10/A13 FBDEV"
Driver          "fbturbo"
Option          "fbdev" "/dev/fb0"
Option          "SwapbuffersWait" "true"
EndSection
```

### Finalize raspi config and reboot 

```bash
sudo apt install raspi-config
sudo raspi-config nonint do_boot_behaviour B2
sudo raspi-config nonint do_wayland W1
# not sure why when installing raspi-config and configuring the boot to desktop, libraspberrypi-dev and libraspberrypi0 get removed, so reinstall them here
# sudo apt install libraspberrypi0 libraspberrypi-dev
# sudo ldconfig
sudo reboot
```

### Configure Touch

```bash
sudo apt install xserver-xorg-input-evdev
sudo cp -rf /usr/share/X11/xorg.conf.d/10-evdev.conf /usr/share/X11/xorg.conf.d/45-evdev.conf
sudo apt install xinput-calibrator
sudo vim /usr/share/X11/xorg.conf.d/99-calibration.conf
```

