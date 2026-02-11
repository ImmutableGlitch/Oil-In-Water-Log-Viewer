# Oil-In-Water Log Viewer
WPF tool to view and analyse data log files from Oil in Water Analysers  

<img src="example.png" width=900>  

This project was created for Jacqueline Hendron, the Senior Director of Engineering at
[Advanced Sensors Limited](https://www.advancedsensors.co.uk/). _Advanced Sensors_ produce a range of
oil-in-water analysers for the oil and gas industry. These products are used to monitor water
quality in several environments such as offshore oil platforms, petroleum refineries, ships or
industrial locations. This is important for the likes of discharge/waste water management and
cooling water emissions so that operators can responsibly abide to environmental
regulations.
The analysers are comprised of one or more instruments used to monitor the concentrations
of oils, solids or gases. The use of optical spectroscopy methods such as laser induced
fluorescence, allow the equipment to determine the concentration as well as composition of
oil. There are also microscopy products which use imaging technology to differentiate
between oils, solids, gases while providing information on size and concentration.

Nearly all hardware and software produce logs to ensure historical events have been recorded
and can be reviewed at a later date. Reviewing these logs can provide insight into potential
issues that arose or provide meta data such as usage or performance patterns to be
extrapolated in order to provide future improvements. This project is written in C# and uses the WPF framework to allow for an MVVM architecture so it be easily adopted to work with bespoke log types. The UI could also be replaced to make use of a different data visualisation library as opposed to the _LiveCharts_ library, since it requires a license, although the frontend code is quite coupled with the view model. The project is not complete and could do with further customisation for the layout, colour schemes and memory optimisation of parsed files.

# Usage

- Load CSV files which will populate the timeline and display a chart relating to the log type (such as spectroscopy)
- Scroll the timeline and charts to zoom in, or click and drag to pan
- Drag the green timeline bars or use the calendar to select/omit logs from being graphed in the charts
- Hover mouse over data points to show a popup with extra information such as date/time/measurements
- Use the options button to select which attributes or individual data points to plot, the chart style to display as over time or stacked, as well as smoothing/sample rate and labels
- Show/hide the panels and charts in view using the toolbar buttons

<img src="example_timeline.gif" width=900>  
<img src="example_show_hide.gif" width=900>  
<img src="example_flyout_features.gif" width=900>  
  

This project is licensed under the MIT License — see LICENSE for details.