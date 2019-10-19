using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace LogViewer
{
    class CustomGraph
    {
        struct Axis
        {
            public GeometryGroup axis;
            public bool isVertical;

            public void Clear()
            {
                // null check
                axis?.Children.Clear();
            }

            public void Add(Geometry line)
            {
                axis?.Children.Add(line);
            }
        }

        struct Graph
        {
            public Canvas canvas;

            public double margin;
            public double xMin;
            public double xMax;
            public double yMin;
            public double yMax;
            public double xStep;
            public double yStep;

            public void Clear()
            {
                canvas?.Children.Clear();
            }

            public void Add(Path p)
            {
                canvas?.Children.Add(p);
            }

            public void Add(Polyline p)
            {
                canvas?.Children.Add(p);
            }
        }

        Graph graph;
        private Axis X;
        private Axis Y;

        PointCollection dataPoints;

        /// <summary>
        /// Manipulates a given canvas to produce a graph
        /// </summary>
        /// <param name="canvas"></param>
        public CustomGraph(Canvas canvas, double margin = 10)
        {
            graph.canvas = canvas;
            graph.margin = margin;

            graph.xMin = margin;
            graph.xMax = canvas.Width - margin;
            graph.yMin = margin;
            graph.yMax = canvas.Height - margin;
            graph.xStep = 0.0095 * (graph.xMax - graph.xMin) - 1.58; // Tried to calc the distance between each data point by analysing graphs made in excel
            graph.yStep = 40;
            //graph.Step = 10;

            X.axis = new GeometryGroup();
            Y.axis = new GeometryGroup();
            Y.isVertical = true;
        }

        public void DrawAxisX()
        {
            //graph.Clear();
            //graph.Add(CreateAxis(X));
        }

        public void DrawAxisY()
        {
            //graph.Clear();
            //graph.Add(CreateAxis(Y));
        }

        public void RedrawEmpty()
        {
            graph.Clear();
            //PlotData();
        }

        public void RedrawData()
        {
            //graph.Clear();
            //graph.Add(CreateAxis(X));
            //graph.Add(CreateAxis(Y));
            //DrawRandomData();
        }

        public void DrawSpectra()
        {
            graph.Clear();
            ReadSpectra(); // grabs data points
            // create X and Y axis at same time. when drawing each tick, plot the data?
            PlotData(); // create X axis based on wavelength
        }

        private void PlotData()
        {
            LineGeometry line;

            X.Clear(); // Clear any existing geometry
            line = new LineGeometry(new Point(graph.xMin, graph.yMax), new Point(graph.xMax, graph.yMax));
            X.Add(line); // Add axis line

            // Add axis ticks
            for (double x = graph.xMin + graph.xStep; x <= graph.xMax; x += graph.xStep)
            {
                X.Add(new LineGeometry(
                    new Point(x, graph.yMax - graph.margin / 2),
                    new Point(x, graph.yMax)
                    ));
            }

            // Add newly drawn axis to graph
            graph.Add(new Path
            {
                StrokeThickness = 1,
                Stroke = Brushes.Gray,
                Data = X.axis
            });

            Y.Clear();
            line = new LineGeometry(new Point(graph.xMin, graph.yMax), new Point(graph.xMin, graph.yMin));
            Y.Add(line);

            for (double y = graph.yMin + graph.yStep; y <= graph.yMax; y += graph.yStep)
            {
                Y.Add(new LineGeometry(
                    new Point(graph.xMin + graph.margin / 2, y),
                    new Point(graph.xMin, y)
                    ));
            }

            graph.Add(new Path
            {
                StrokeThickness = 1,
                Stroke = Brushes.Gray,
                Data = Y.axis
            });

            // Fit the data into the graph
            var polyline = new Polyline
            {
                Stroke = Brushes.Aqua,
                StrokeThickness = 1,
            };
            double iterateX = graph.xMin + graph.xStep;
            foreach (var point in dataPoints)
            {
                polyline.Points.Add(new Point(iterateX, graph.yMax - (graph.yStep * point.Y)));
                iterateX += graph.xStep;
            }

            graph.Add(polyline);
        }

        private void DrawRandomData()
        {
            //Generate and draw random data
            Brush[] brushes = { Brushes.PaleVioletRed, Brushes.ForestGreen, Brushes.CornflowerBlue };
            var random = new Random();
            for (int dataSet = 0; dataSet < 3; dataSet++)
            {
                int last_y = random.Next((int)graph.yMin, (int)graph.yMax);

                var points = new PointCollection();
                for (double x = graph.xMin; x <= graph.xMax; x += graph.xStep)
                {
                    last_y = random.Next(last_y - (int)graph.yStep, last_y + (int)graph.yStep);
                    if (last_y < graph.yMin) last_y = (int)graph.yMin;
                    if (last_y > graph.yMax) last_y = (int)graph.yMax;
                    points.Add(new Point(x, last_y));
                }

                var polyline = new Polyline
                {
                    Stroke = brushes[dataSet],
                    StrokeThickness = 2,
                    Points = points
                };

                graph.Add(polyline);
            }
        }

        public void ReadSpectra()
        {
            // take spectra data
            // use checks to ensure it is for spectra
            // first line is 100,Spec Info,Version=REL_4_00_00
            // This will read all lines ignoring the last empty line
            string rawData = Properties.Resources.dummySpectraPartial;
            var rawDataLines = rawData.Split(new string[] { "\n" }, StringSplitOptions.RemoveEmptyEntries);

            //DateTime dateTime;
            //string units;

            // logs are taken in as string, need to take values and convert to float with 2DP?
            dataPoints = new PointCollection();

            // Print wavelength and reading which is line 6 onwards
            for (int i = 5; i < rawDataLines.Length; i++)
            {
                //Console.WriteLine(rawData[i]);
                var splitData = rawDataLines[i].Split(',');
                dataPoints.Add(
                    new Point(double.Parse(splitData[0]),
                              double.Parse(splitData[1]))
                );
            }

            // match amount of X axis ticks to amount of data points
            graph.xStep = (graph.xMax - graph.xMin) / dataPoints.Count;

            // Grab size range for Y values
            double smallest = 0, largest = 0;
            foreach (var point in dataPoints)
            {
                if (point.Y < smallest) smallest = point.Y;
                else if (point.Y > largest) largest = point.Y;
            }

            // scale the available pixels to match range of Y data values
            graph.yStep = (graph.yMax - graph.yMin) / (largest-smallest);
        }
    }
}
