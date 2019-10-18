using System;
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
            public double Step { get { return 10; } }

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

            X.axis = new GeometryGroup();
            Y.axis = new GeometryGroup();
            Y.isVertical = true;
        }

        public void DrawAxisX()
        {
            graph.Clear();
            graph.Add(CreateAxis(X));
        }

        public void DrawAxisY()
        {
            graph.Clear();
            graph.Add(CreateAxis(Y));
        }

        public void RedrawEmpty()
        {
            graph.Clear();
            graph.Add(CreateAxis(X));
            graph.Add(CreateAxis(Y));
        }

        public void RedrawData()
        {
            graph.Clear();
            graph.Add(CreateAxis(X));
            graph.Add(CreateAxis(Y));
            DrawRandomData();
        }

        public void DrawSpectra()
        {
            graph.Clear();
            graph.Add(CreateAxis(X));
            graph.Add(CreateAxis(Y));
            ReadSpectra();
        }

        /// <summary>
        /// Determine the spacial points of the axis
        /// </summary>
        /// <param name="axis">The axis to create</param>
        /// <returns>Returns a path which can be drawn on the graph</returns>
        private Path CreateAxis(Axis axis)
        {
            axis.Clear(); // Clear any existing geometry
            LineGeometry line;

            if (axis.isVertical)
                line = new LineGeometry(new Point(graph.xMin, graph.yMax), new Point(graph.xMin, graph.yMin));
            else
                line = new LineGeometry(new Point(graph.xMin, graph.yMax), new Point(graph.xMax, graph.yMax));

            axis.axis.Children.Add(line); // Add axis line

            if (axis.isVertical) // Add each tick for the axis
            {
                for (double y = graph.yMin + axis.Step; y <= graph.yMax; y += axis.Step)
                {
                    axis.Add(new LineGeometry(
                        new Point(graph.xMin + graph.margin / 2, y),
                        new Point(graph.xMin, y)
                        ));
                }
            }
            else
            {
                for (double x = graph.xMin + axis.Step; x <= graph.xMax; x += axis.Step)
                {
                    axis.Add(new LineGeometry(
                        new Point(x, graph.yMax - graph.margin / 2),
                        new Point(x, graph.yMax)
                        ));
                }
            }

            var path = new Path
            {
                StrokeThickness = 1,
                Stroke = Brushes.Gray,
                Data = axis.axis
            };

            return path;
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
                for (double x = graph.xMin; x <= graph.xMax; x += X.Step)
                {
                    last_y = random.Next(last_y - 10, last_y + 10);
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
            var rawDataLines = rawData.Split(new string[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries);

            //string fileLocation = System.IO.Path.Combine(Environment.CurrentDirectory, "dummySpectraPartial.csv");
            //var rawData = System.IO.File.ReadAllLines(fileLocation);

            DateTime dateTime;
            string units;

            // logs are taken in as string, need to take values and convert to float with 2DP?
            var points = new PointCollection();

            // Print wavelength and reading which is line 6 onwards
            for (int i = 5; i < rawDataLines.Length; i++)
            {
                //Console.WriteLine(rawData[i]);
                var splitData = rawDataLines[i].Split(',');
                points.Add(
                    new Point(double.Parse(splitData[0]),
                              double.Parse(splitData[1]))
                );
            }

            var polyline = new Polyline
            {
                Stroke = Brushes.DeepPink,
                StrokeThickness = 2,
                Points = points
            };

            graph.Add(polyline);
        }
    }
}
