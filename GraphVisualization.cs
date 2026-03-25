using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace MyLibrary
{
    public static class GraphVisualization
    {
        public static void Visualize(Graph g, string title = "Визуализация графа")
        {
            if (g == null) throw new ArgumentNullException(nameof(g));

            var form = new GraphForm(g, title ?? "Визуализация графа");

            // Если мы уже внутри WinForms цикла сообщений — просто показываем окно
            if (System.Windows.Forms.Application.MessageLoop)
            {
                form.Show();
                return;
            }

            // Для запуска из Console-приложения
            System.Windows.Forms.Application.EnableVisualStyles();
            System.Windows.Forms.Application.Run(form);
        }

        private sealed class GraphForm : Form
        {
            private readonly Graph _graph;
            private readonly string _title;

            public GraphForm(Graph graph, string title)
            {
                _graph = graph;
                _title = title;

                Text = _title;
                Width = 760;
                Height = 760;
                BackColor = Color.White;
                DoubleBuffered = true;
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);

                Graphics gr = e.Graphics;
                gr.SmoothingMode = SmoothingMode.AntiAlias;

                int n = _graph.VertexCount;
                if (n == 0)
                {
                    gr.DrawString("Граф пуст.", Font, Brushes.Black, 10, 10);
                    return;
                }

                int cx = ClientSize.Width / 2;
                int cy = ClientSize.Height / 2;
                float R = Math.Min(cx, cy) - 110;
                if (R < 60) R = 60;

                PointF[] p = new PointF[n];
                for (int i = 0; i < n; i++)
                {
                    double a = 2.0 * Math.PI * i / n;
                    p[i] = new PointF(
                        cx + (float)(R * Math.Cos(a)),
                        cy + (float)(R * Math.Sin(a))
                    );
                }

                using (var titleFont = new Font("Arial", 14, FontStyle.Bold))
                {
                    var ts = gr.MeasureString(_title, titleFont);
                    gr.DrawString(_title, titleFont, Brushes.Black, (ClientSize.Width - ts.Width) / 2, 10);
                }

                using (var edgePen = new Pen(Color.Black, 2))
                using (var arrowPen = new Pen(Color.Black, 2))
                {
                    arrowPen.CustomEndCap = new AdjustableArrowCap(5, 6, true);

                    for (int u = 0; u < n; u++)
                    {
                        foreach (var kv in _graph.Neighbors(u))
                        {
                            int v = kv.Key;
                            if (!_graph.Directed && u > v) continue;

                            if (u == v)
                            {
                                gr.DrawEllipse(edgePen, p[u].X + 10, p[u].Y - 40, 36, 36);
                                continue;
                            }

                            if (_graph.Directed)
                                DrawArrow(gr, arrowPen, p[u], p[v]);
                            else
                                gr.DrawLine(edgePen, p[u], p[v]);
                        }
                    }
                }

                const float vr = 26f;
                using (var vPen = new Pen(Color.Black, 2))
                using (var vBrush = new SolidBrush(Color.LightBlue))
                using (var font = new Font("Arial", 12, FontStyle.Bold))
                {
                    for (int i = 0; i < n; i++)
                    {
                        gr.FillEllipse(vBrush, p[i].X - vr, p[i].Y - vr, 2 * vr, 2 * vr);
                        gr.DrawEllipse(vPen, p[i].X - vr, p[i].Y - vr, 2 * vr, 2 * vr);

                        string label = (i + 1).ToString();
                        var s = gr.MeasureString(label, font);
                        gr.DrawString(label, font, Brushes.Black, p[i].X - s.Width / 2, p[i].Y - s.Height / 2);
                    }
                }
            }

            private static void DrawArrow(Graphics g, Pen pen, PointF a, PointF b)
            {
                var (p1, p2) = ShortenLine(a, b, 28f);
                g.DrawLine(pen, p1, p2);
            }

            private static (PointF, PointF) ShortenLine(PointF a, PointF b, float shortenFromEnd)
            {
                float dx = b.X - a.X;
                float dy = b.Y - a.Y;
                float len = (float)Math.Sqrt(dx * dx + dy * dy);
                if (len < 1e-3f) return (a, b);

                float ux = dx / len;
                float uy = dy / len;
                var b2 = new PointF(b.X - ux * shortenFromEnd, b.Y - uy * shortenFromEnd);
                return (a, b2);
            }
        }
    }
}