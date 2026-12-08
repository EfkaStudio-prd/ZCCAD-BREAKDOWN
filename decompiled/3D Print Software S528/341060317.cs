using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Timers;
using System.Windows.Forms;

internal class _341060317 : Form
{
	private delegate void _341060318(string _42694109);

	private static _341060317 _52342115;

	private static System.Timers.Timer _52342116;

	private static System.Timers.Timer _52342117;

	private static System.Windows.Forms.Timer _52342118;

	private static int _52342119;

	private static DialogResult _52342120;

	private static string _52342121;

	private static string _52342122;

	private static string _52342123;

	private static Icon _52342124;

	private static int _52342125;

	private static bool _52342126;

	public static int _52342127;

	public static bool _52342128;

	public static bool _52342129;

	private Label _52342130;

	private Panel _52342131;

	private IContainer _52342132;

	private Button _52342133;

	protected override void Dispose(bool _787692664)
	{
		int num;
		if (17 - 16 != 0)
		{
			bool flag = _787692664;
			if (-64 + 65 == 0)
			{
				goto IL_009f;
			}
			if (!flag)
			{
				num = 1;
				if (39 - 39 == 0)
				{
					goto IL_005c;
				}
				goto IL_008f;
			}
			if (-11 - -12 != 0)
			{
				if (true)
				{
					IContainer container = _52342132;
					if (123 - 123 == 0)
					{
						if (true)
						{
							num = ((container == null) ? 1 : 0);
							if (43 + -43 == 0)
							{
								goto IL_005c;
							}
							goto IL_006c;
						}
						goto IL_009f;
					}
				}
				goto IL_00d4;
			}
		}
		goto IL_006c;
		IL_002a:
		if (true)
		{
		}
		goto IL_009f;
		IL_005c:
		bool flag2 = (byte)num != 0;
		if (15 - 14 != 0)
		{
			bool flag3 = flag2;
			if (true)
			{
				if (flag3)
				{
					goto IL_003a;
				}
				if (-18 - -18 == 0)
				{
					goto IL_002a;
				}
			}
			goto IL_009f;
		}
		goto IL_008f;
		IL_00d4:
		if (-82 + 83 == 0)
		{
			goto IL_002a;
		}
		return;
		IL_008f:
		if (95 - 95 == 0)
		{
			goto IL_003a;
		}
		goto IL_006c;
		IL_009f:
		while (96 - 95 == 0)
		{
		}
		IContainer container2 = _52342132;
		if (21 - 21 == 0)
		{
			container2.Dispose();
			if (50 - 49 == 0)
			{
				goto IL_002a;
			}
			goto IL_006c;
		}
		goto IL_008f;
		IL_006c:
		if (102 - 102 != 0)
		{
			goto IL_003a;
		}
		goto IL_008f;
		IL_003a:
		if (-89 + 89 == 0)
		{
			bool disposing = _787692664;
			if (-104 - -105 != 0)
			{
				base.Dispose(disposing);
				if (17 - 16 != 0)
				{
					goto IL_00d4;
				}
			}
		}
		goto IL_009f;
	}

	private void _52342102()
	{
		if (-9 - -10 != 0)
		{
			if (28 - 27 == 0)
			{
				goto IL_0dbd;
			}
			Button button = new Button();
			if (63 - 62 != 0)
			{
				_52342133 = button;
				if (-38 - -39 != 0)
				{
					if (44 - 44 != 0)
					{
						goto IL_0a11;
					}
					Label label = new Label();
					if (4 - 3 != 0)
					{
						_52342130 = label;
						if (true)
						{
							if (115 - 115 != 0)
							{
								goto IL_077b;
							}
							Panel panel = new Panel();
							if (-27 - -28 == 0)
							{
								goto IL_02b8;
							}
							_52342131 = panel;
							if (-60 - -60 == 0)
							{
								if (100 + -100 == 0)
								{
									Panel panel2 = _52342131;
									if (37 - 37 == 0)
									{
										panel2.SuspendLayout();
										if (89 - 88 == 0)
										{
											goto IL_0370;
										}
										if (-53 + 53 != 0)
										{
											goto IL_079f;
										}
										if (-110 - -111 == 0)
										{
											goto IL_0dbd;
										}
										SuspendLayout();
										if (-69 - -70 != 0)
										{
											if (72 + -72 != 0)
											{
												goto IL_093c;
											}
											if (-116 - -116 != 0)
											{
												goto IL_026f;
											}
											Button button2 = _52342133;
											if (61 - 61 != 0)
											{
												goto IL_0609;
											}
											if (2 - 1 == 0)
											{
												goto IL_03c1;
											}
											button2.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
											if (-8 - -9 == 0)
											{
												goto IL_0677;
											}
											if (105 + -104 == 0)
											{
												goto IL_05c2;
											}
											if (51 - 50 == 0)
											{
												goto IL_0df8;
											}
											Button button3 = _52342133;
											if (-66 + 66 != 0)
											{
												goto IL_02a7;
											}
											if (118 - 118 != 0)
											{
												goto IL_077b;
											}
											button3.AutoSize = true;
											if (47 + -47 != 0)
											{
												goto IL_0ab4;
											}
											if (57 - 57 == 0)
											{
												if (-24 + 24 != 0)
												{
													goto IL_02ec;
												}
												Button button4 = _52342133;
												if (121 + -121 != 0)
												{
													goto IL_018e;
												}
												if (-59 + 59 != 0)
												{
													goto IL_0ede;
												}
												button4.DialogResult = DialogResult.Cancel;
												if (-13 + 13 == 0)
												{
													if (105 - 105 != 0)
													{
														goto IL_02b8;
													}
													if (-19 + 19 == 0)
													{
														Button button5 = _52342133;
														if (93 - 92 == 0)
														{
															goto IL_00cd;
														}
														if (22 - 22 == 0)
														{
															if (14 - 13 == 0)
															{
																goto IL_0609;
															}
															Point location = new Point(193, 14);
															if (65 - 64 != 0)
															{
																button5.Location = location;
																if (101 - 100 == 0)
																{
																	goto IL_02dc;
																}
																if (74 - 73 == 0)
																{
																	goto IL_0156;
																}
																if (99 - 99 != 0)
																{
																	goto IL_026f;
																}
																Button button6 = _52342133;
																if (true)
																{
																	if (79 - 78 != 0)
																	{
																		button6.Name = "m_btnCancel";
																		if (-21 + 21 == 0)
																		{
																			if (109 - 109 != 0)
																			{
																				goto IL_0494;
																			}
																			if (32 + -32 == 0)
																			{
																				Button button7 = _52342133;
																				if (-81 + 81 != 0)
																				{
																					goto IL_0815;
																				}
																				if (-103 - -103 == 0)
																				{
																					if (true)
																					{
																						Size size = new Size(89, 24);
																						if (true)
																						{
																							button7.Size = size;
																							if (27 + -26 != 0)
																							{
																								if (86 - 85 == 0)
																								{
																									goto IL_01c3;
																								}
																								if (82 + -82 == 0)
																								{
																									Button button8 = _52342133;
																									if (-11 + 12 != 0)
																									{
																										if (-14 - -15 != 0)
																										{
																											button8.TabIndex = 1;
																											if (52 - 52 == 0)
																											{
																												if (-58 - -58 != 0)
																												{
																													goto IL_0a32;
																												}
																												goto IL_0d63;
																											}
																											goto IL_00f2;
																										}
																										goto IL_0043;
																									}
																									goto IL_035f;
																								}
																							}
																							goto IL_0742;
																						}
																					}
																					goto IL_07f4;
																				}
																				goto IL_0dbd;
																			}
																			goto IL_0a11;
																		}
																		goto IL_0a32;
																	}
																	goto IL_0732;
																}
																goto IL_0ecd;
															}
														}
														goto IL_085d;
													}
													goto IL_0711;
												}
											}
										}
									}
									goto IL_0732;
								}
							}
							goto IL_035f;
						}
						goto IL_0d98;
					}
					goto IL_084d;
				}
				goto IL_0b13;
			}
			goto IL_0ab4;
		}
		goto IL_00f2;
		IL_0732:
		if (-14 + 14 != 0)
		{
			goto IL_0742;
		}
		return;
		IL_0ab4:
		if (127 + -127 == 0)
		{
			goto IL_093c;
		}
		goto IL_0df8;
		IL_0043:
		if (-89 + 89 == 0)
		{
		}
		goto IL_109b;
		IL_0d98:
		if (103 - 103 == 0)
		{
			Panel panel3 = _52342131;
			if (-(-1) != 0)
			{
				if (26 - 25 == 0)
				{
					goto IL_07d3;
				}
				panel3.Dock = DockStyle.Bottom;
				if (-119 - -120 == 0)
				{
					goto IL_0742;
				}
			}
			goto IL_02b8;
		}
		goto IL_0370;
		IL_00f2:
		if (-48 + 48 != 0)
		{
			goto IL_109b;
		}
		if (-40 - -41 != 0)
		{
			AutoScaleMode = AutoScaleMode.Font;
			if (99 + -99 == 0)
			{
				goto IL_02ec;
			}
			goto IL_07d3;
		}
		goto IL_026f;
		IL_0687:
		if (-40 - -41 == 0)
		{
			goto IL_077b;
		}
		goto IL_0ecd;
		IL_0ecd:
		if (125 - 125 == 0)
		{
			Panel panel4 = _52342131;
			if (21 - 20 == 0)
			{
				goto IL_02ec;
			}
			if (true)
			{
				panel4.ResumeLayout(performLayout: false);
				if (65 - 65 == 0)
				{
					goto IL_05c2;
				}
				goto IL_0815;
			}
			goto IL_0dbd;
		}
		goto IL_0711;
		IL_109b:
		if (110 + -109 != 0)
		{
			if (110 + -110 != 0)
			{
				goto IL_0df8;
			}
			ResumeLayout(performLayout: false);
			if (true)
			{
			}
			goto IL_0ab4;
		}
		goto IL_0370;
		IL_0069:
		if (15 - 14 == 0)
		{
			goto IL_05f9;
		}
		goto IL_0dbd;
		IL_02b8:
		if (-36 - -36 == 0)
		{
			goto IL_0609;
		}
		goto IL_0dbd;
		IL_0370:
		if (62 - 61 != 0)
		{
			Panel panel5 = _52342131;
			if (-120 - -121 != 0)
			{
				if (39 - 39 == 0)
				{
					if (5 - 5 != 0)
					{
						goto IL_062c;
					}
					Size maximumSize = new Size(0, 50);
					if (85 + -85 != 0)
					{
						goto IL_08da;
					}
					panel5.MaximumSize = maximumSize;
					if (-94 + 94 == 0)
					{
						goto IL_0069;
					}
				}
				goto IL_0677;
			}
			goto IL_00cd;
		}
		goto IL_0494;
		IL_0891:
		if (-69 + 69 != 0)
		{
			goto IL_026f;
		}
		goto IL_0a32;
		IL_0a32:
		if (-89 + 89 == 0)
		{
			if (120 - 119 != 0)
			{
				Button cancelButton = _52342133;
				if (102 - 102 != 0)
				{
					goto IL_0a11;
				}
				CancelButton = cancelButton;
				if (true)
				{
					goto IL_07d3;
				}
				goto IL_0b5a;
			}
			goto IL_0687;
		}
		goto IL_07e3;
		IL_0a11:
		if (-128 - 127 != 0)
		{
			Panel panel6 = _52342131;
			if (50 + -49 == 0)
			{
				goto IL_0069;
			}
			if (-21 - -22 != 0)
			{
				if (126 - 125 == 0)
				{
					goto IL_05f9;
				}
				Size size2 = new Size(294, 50);
				if (119 - 118 != 0)
				{
					panel6.Size = size2;
					if (42 + -41 == 0)
					{
						goto IL_00f2;
					}
					goto IL_0df8;
				}
				goto IL_0711;
			}
			goto IL_077b;
		}
		goto IL_0732;
		IL_0815:
		if (18 + -18 != 0)
		{
			goto IL_0df8;
		}
		if (true)
		{
			MaximizeBox = false;
			if (true)
			{
				goto IL_02dc;
			}
			goto IL_0609;
		}
		goto IL_077b;
		IL_0711:
		if (true)
		{
			goto IL_017d;
		}
		goto IL_0370;
		IL_0494:
		if (78 + -78 == 0)
		{
			goto IL_079f;
		}
		goto IL_0df8;
		IL_0df8:
		if (-114 + 114 == 0)
		{
			goto IL_00cd;
		}
		goto IL_05f9;
		IL_05f9:
		if (12 + -12 == 0)
		{
			goto IL_02a7;
		}
		goto IL_02ec;
		IL_02ec:
		if (true)
		{
			goto IL_01c3;
		}
		goto IL_025e;
		IL_025e:
		if (46 - 46 == 0)
		{
			if (-0 != 0)
			{
				goto IL_0dbd;
			}
			FormBorderStyle = FormBorderStyle.FixedDialog;
			if (-55 + 55 != 0)
			{
				goto IL_0494;
			}
		}
		goto IL_085d;
		IL_018e:
		if (true)
		{
			goto IL_03c1;
		}
		goto IL_0b13;
		IL_084d:
		if (true)
		{
		}
		goto IL_0a11;
		IL_085d:
		if (70 + -70 != 0)
		{
			goto IL_07e3;
		}
		goto IL_0815;
		IL_07e3:
		if (42 - 41 != 0)
		{
			Panel panel7 = _52342131;
			if (21 + -21 == 0)
			{
				panel7.PerformLayout();
				if (-87 - -87 == 0)
				{
					goto IL_0043;
				}
				goto IL_0370;
			}
			goto IL_0732;
		}
		goto IL_062c;
		IL_0ede:
		if (-17 - -18 == 0)
		{
			goto IL_093c;
		}
		goto IL_0b13;
		IL_077b:
		if (-74 - -75 == 0)
		{
			goto IL_02a7;
		}
		goto IL_0370;
		IL_062c:
		if (-10 + 10 != 0)
		{
			goto IL_03c1;
		}
		goto IL_0742;
		IL_03c1:
		if (-47 - -47 != 0)
		{
			goto IL_079f;
		}
		Control.ControlCollection controls = Controls;
		if (55 + -54 == 0)
		{
			goto IL_0732;
		}
		if (119 + -119 == 0)
		{
			Panel value = _52342131;
			if (-5 + 5 == 0)
			{
				controls.Add(value);
				if (-72 + 72 != 0)
				{
					goto IL_062c;
				}
				goto IL_0711;
			}
			goto IL_0156;
		}
		goto IL_084d;
		IL_0b13:
		if (111 - 111 == 0)
		{
			if (-4 + 4 == 0)
			{
				Text = "Default caption";
				if (122 - 122 == 0)
				{
					goto IL_05f9;
				}
				goto IL_0b5a;
			}
			goto IL_077b;
		}
		goto IL_0dbd;
		IL_00cd:
		if (85 - 85 != 0)
		{
			goto IL_0494;
		}
		Panel panel8 = _52342131;
		if (-105 - -105 != 0)
		{
			goto IL_0370;
		}
		if (124 + -124 == 0)
		{
			panel8.TabIndex = 2;
			if (true)
			{
				goto IL_062c;
			}
			goto IL_0732;
		}
		goto IL_00f2;
		IL_026f:
		if (115 + -115 != 0)
		{
			goto IL_01c3;
		}
		goto IL_025e;
		IL_0b5a:
		if (76 + -76 == 0)
		{
			if (38 - 37 == 0)
			{
				goto IL_0069;
			}
			if (32 + -32 == 0)
			{
				Size clientSize = new Size(294, 144);
				if (-18 - -18 != 0)
				{
					goto IL_084d;
				}
				ClientSize = clientSize;
				if (true)
				{
					goto IL_018e;
				}
			}
			goto IL_05c2;
		}
		goto IL_09b3;
		IL_079f:
		if (true)
		{
			if (92 + -91 == 0)
			{
				goto IL_09b3;
			}
			Name = "WaitMessageBox";
			if (85 + -85 != 0)
			{
				goto IL_02ec;
			}
			goto IL_0677;
		}
		goto IL_0dbd;
		IL_093c:
		if (12 + -11 == 0)
		{
			goto IL_07e3;
		}
		PerformLayout();
		if (true)
		{
			goto IL_0732;
		}
		goto IL_0a32;
		IL_07f4:
		if (29 - 29 == 0)
		{
			goto IL_00f2;
		}
		goto IL_0dbd;
		IL_0dbd:
		if (49 - 48 != 0)
		{
			Panel panel9 = _52342131;
			if (120 + -120 == 0)
			{
				if (-40 + 40 == 0)
				{
					panel9.Name = "m_panel";
					if (99 - 98 == 0)
					{
						goto IL_0370;
					}
					goto IL_084d;
				}
				goto IL_0d98;
			}
			goto IL_0156;
		}
		goto IL_07f4;
		IL_017d:
		if (-89 + 90 == 0)
		{
			goto IL_062c;
		}
		Control.ControlCollection controls2 = Controls;
		if (-(-1) == 0)
		{
			goto IL_0609;
		}
		if (117 - 117 != 0)
		{
			goto IL_0df8;
		}
		Label value2 = _52342130;
		if (true)
		{
			controls2.Add(value2);
			if (-12 - -12 != 0)
			{
				goto IL_0069;
			}
			goto IL_026f;
		}
		goto IL_0370;
		IL_08da:
		if (-37 + 38 == 0)
		{
			goto IL_0677;
		}
		if (87 + -86 == 0)
		{
			goto IL_03c1;
		}
		StartPosition = FormStartPosition.CenterScreen;
		if (106 - 106 != 0)
		{
			goto IL_093c;
		}
		goto IL_0ede;
		IL_0677:
		if (-8 - -8 == 0)
		{
			goto IL_0156;
		}
		goto IL_0a11;
		IL_0156:
		if (-87 + 87 != 0)
		{
			goto IL_0609;
		}
		if (108 + -108 != 0)
		{
			goto IL_01c3;
		}
		ShowIcon = false;
		if (-71 - -71 == 0)
		{
			goto IL_09b3;
		}
		goto IL_0d98;
		IL_02dc:
		if (-78 + 78 == 0)
		{
			goto IL_035f;
		}
		goto IL_0a11;
		IL_035f:
		if (-30 + 30 != 0)
		{
			goto IL_00cd;
		}
		if (-75 - -75 != 0)
		{
			goto IL_02ec;
		}
		MinimizeBox = false;
		if (6 - 6 != 0)
		{
			goto IL_00f2;
		}
		goto IL_0494;
		IL_0609:
		if (92 + -91 == 0)
		{
			goto IL_0732;
		}
		Panel panel10 = _52342131;
		if (-110 + 110 == 0)
		{
			if (-93 + 94 == 0)
			{
				goto IL_035f;
			}
			if (-102 + 102 == 0)
			{
				Point location2 = new Point(0, 94);
				if (-48 - -49 == 0)
				{
					goto IL_0dbd;
				}
				panel10.Location = location2;
				if (77 + -76 == 0)
				{
					goto IL_05c2;
				}
				goto IL_077b;
			}
			goto IL_07d3;
		}
		goto IL_0d63;
		IL_01c3:
		if (6 - 5 != 0)
		{
			Color controlLightLight = SystemColors.ControlLightLight;
			if (81 - 80 == 0)
			{
				goto IL_0815;
			}
			BackColor = controlLightLight;
			if (-70 - -71 == 0)
			{
				goto IL_02b8;
			}
			goto IL_0891;
		}
		goto IL_017d;
		IL_05c2:
		if (39 - 39 == 0)
		{
			goto IL_07e3;
		}
		goto IL_09b3;
		IL_09b3:
		if (12 + -12 != 0)
		{
			goto IL_07f4;
		}
		goto IL_08da;
		IL_07d3:
		if (94 - 93 == 0)
		{
			goto IL_0a11;
		}
		goto IL_0b5a;
		IL_02a7:
		if (8 - 7 != 0)
		{
			if (50 - 49 == 0)
			{
				goto IL_0711;
			}
			if (-103 + 104 == 0)
			{
				goto IL_025e;
			}
			EventHandler value3 = _52342107;
			if (-41 - -41 != 0)
			{
				goto IL_0742;
			}
			Load += value3;
			if (-57 + 57 == 0)
			{
				goto IL_0687;
			}
			goto IL_09b3;
		}
		goto IL_0370;
		IL_0d63:
		if (-48 - -49 != 0)
		{
			Button button9 = _52342133;
			if (15 - 14 == 0)
			{
				goto IL_077b;
			}
			if (112 - 112 != 0)
			{
				goto IL_0156;
			}
			button9.Text = "&Cancel";
			if (-75 - -75 != 0)
			{
				goto IL_0609;
			}
			if (-85 + 86 == 0)
			{
				goto IL_02b8;
			}
			if (-119 + 120 == 0)
			{
				goto IL_07f4;
			}
			Button button10 = _52342133;
			if (-51 - -52 == 0)
			{
				goto IL_062c;
			}
			if (-18 - -19 != 0)
			{
				button10.UseVisualStyleBackColor = true;
				if (-74 - -74 != 0)
				{
					goto IL_079f;
				}
				if (-123 - -124 == 0)
				{
					goto IL_0732;
				}
				if (-71 + 71 == 0)
				{
					Button button11 = _52342133;
					if (-124 - -125 == 0)
					{
						goto IL_0df8;
					}
					if (-8 + 9 != 0)
					{
						if (-66 - -66 != 0)
						{
							goto IL_0891;
						}
						EventHandler value4 = _52342105;
						if (-107 + 107 == 0)
						{
							button11.Click += value4;
							if (-32 - -32 == 0)
							{
								if (true)
								{
									if (24 + -23 != 0)
									{
										Label label2 = _52342130;
										if (127 - 127 != 0)
										{
											goto IL_00f2;
										}
										if (40 + -39 == 0)
										{
											goto IL_0df8;
										}
										label2.AutoSize = true;
										if (57 + -57 != 0)
										{
											goto IL_0ede;
										}
										if (88 + -88 == 0)
										{
											if (15 - 15 == 0)
											{
												Label label3 = _52342130;
												if (35 + -35 != 0)
												{
													goto IL_018e;
												}
												if (-112 + 112 == 0)
												{
													if (-65 + 65 != 0)
													{
														goto IL_0a11;
													}
													Point location3 = new Point(53, 36);
													if (120 - 120 != 0)
													{
														goto IL_07d3;
													}
													label3.Location = location3;
													if (2 + -2 != 0)
													{
														goto IL_0043;
													}
													if (55 - 54 == 0)
													{
														goto IL_0b13;
													}
													if (87 - 86 == 0)
													{
														goto IL_0687;
													}
													Label label4 = _52342130;
													if (-113 + 113 != 0)
													{
														goto IL_084d;
													}
													if (-106 - -107 == 0)
													{
														goto IL_02ec;
													}
													label4.Name = "m_form_message";
													if (-124 - -124 != 0)
													{
														goto IL_079f;
													}
													if (-63 + 64 == 0)
													{
														goto IL_0742;
													}
													if (94 - 94 == 0)
													{
														Label label5 = _52342130;
														if (25 + -25 != 0)
														{
															goto IL_00f2;
														}
														if (-62 + 63 == 0)
														{
															goto IL_05c2;
														}
														if (86 - 85 == 0)
														{
															goto IL_0732;
														}
														Size size3 = new Size(89, 17);
														if (20 + -19 == 0)
														{
															goto IL_02b8;
														}
														label5.Size = size3;
														if (-67 + 68 == 0)
														{
															goto IL_0742;
														}
														if (-70 - -71 == 0)
														{
															goto IL_0069;
														}
														if (93 + -93 != 0)
														{
															goto IL_0ab4;
														}
														Label label6 = _52342130;
														if (true)
														{
															if (-2 - -2 != 0)
															{
																goto IL_02ec;
															}
															label6.TabIndex = 0;
															if (-16 + 16 == 0)
															{
																if (92 + -91 == 0)
																{
																	goto IL_0a11;
																}
																if (-7 - -7 != 0)
																{
																	goto IL_077b;
																}
																Label label7 = _52342130;
																if (-48 + 48 != 0)
																{
																	goto IL_0609;
																}
																if (35 - 34 == 0)
																{
																	goto IL_017d;
																}
																label7.Text = "Default message";
																if (118 - 118 != 0)
																{
																	goto IL_0a32;
																}
																if (-123 - -124 == 0)
																{
																	goto IL_0d98;
																}
																if (-101 - -102 == 0)
																{
																	goto IL_02b8;
																}
																Label label8 = _52342130;
																if (-96 - -96 != 0)
																{
																	goto IL_0df8;
																}
																if (-100 + 100 != 0)
																{
																	goto IL_0815;
																}
																label8.TextAlign = ContentAlignment.MiddleCenter;
																if (113 - 113 != 0)
																{
																	goto IL_01c3;
																}
																if (-60 - -61 != 0)
																{
																	if (22 + -22 == 0)
																	{
																		Label label9 = _52342130;
																		if (95 + -95 == 0)
																		{
																			if (-128 + -127 == 0)
																			{
																				goto IL_079f;
																			}
																			label9.UseCompatibleTextRendering = true;
																			if (true)
																			{
																				if (26 - 25 == 0)
																				{
																					goto IL_018e;
																				}
																				if (54 - 54 == 0)
																				{
																					Panel panel11 = _52342131;
																					if (-6 - -6 == 0)
																					{
																						Color control = SystemColors.Control;
																						if (-102 + 102 == 0)
																						{
																							panel11.BackColor = control;
																							if (-104 - -104 != 0)
																							{
																								goto IL_02b8;
																							}
																							if (-101 + 102 == 0)
																							{
																								goto IL_01c3;
																							}
																							if (-33 + 33 != 0)
																							{
																								goto IL_0891;
																							}
																							Panel panel12 = _52342131;
																							if (84 + -83 != 0)
																							{
																								Control.ControlCollection controls3 = panel12.Controls;
																								if (104 + -103 == 0)
																								{
																									goto IL_084d;
																								}
																								if (-119 - -120 != 0)
																								{
																									Button value5 = _52342133;
																									if (8 + -8 != 0)
																									{
																										goto IL_035f;
																									}
																									controls3.Add(value5);
																									if (-56 - -57 == 0)
																									{
																										goto IL_0069;
																									}
																									if (-55 - -56 == 0)
																									{
																										goto IL_0742;
																									}
																									goto IL_0d98;
																								}
																								goto IL_0370;
																							}
																						}
																						goto IL_0b13;
																					}
																					goto IL_0ab4;
																				}
																				goto IL_0ecd;
																			}
																		}
																		goto IL_109b;
																	}
																	goto IL_0742;
																}
															}
															goto IL_05f9;
														}
													}
												}
												goto IL_077b;
											}
											goto IL_02a7;
										}
									}
									goto IL_02dc;
								}
								goto IL_0d98;
							}
							goto IL_0742;
						}
					}
					goto IL_084d;
				}
				goto IL_0742;
			}
		}
		goto IL_05f9;
		IL_0742:
		if (-107 - -107 == 0)
		{
			if (-112 + 113 == 0)
			{
				goto IL_07e3;
			}
			if (90 + -90 != 0)
			{
				goto IL_05f9;
			}
			SizeF sizeF = new SizeF(6f, 13f);
			if (34 + -34 != 0)
			{
				goto IL_0069;
			}
			AutoScaleDimensions = sizeF;
			if (-87 + 88 == 0)
			{
				goto IL_02a7;
			}
			goto IL_07f4;
		}
		goto IL_02b8;
	}

	public _341060317()
	{
		while (85 - 85 != 0)
		{
		}
		while (-103 + 104 == 0)
		{
		}
		_52342132 = null;
		while (102 - 102 != 0)
		{
		}
		while (39 - 39 != 0)
		{
		}
		base._002Ector();
		while (15 - 14 == 0)
		{
		}
		while (-18 - -18 != 0)
		{
		}
		while (81 - 80 == 0)
		{
		}
		while (-112 + 113 == 0)
		{
		}
		_52342102();
		while (50 - 49 == 0)
		{
		}
		while (-32 - -33 == 0)
		{
		}
		while (-89 + 89 != 0)
		{
		}
	}

	public static DialogResult _52342103(string _560812692)
	{
		if (-66 - -66 == 0)
		{
			if (true)
			{
				_52342122 = _560812692;
				if (-79 - -80 == 0)
				{
					goto IL_0007;
				}
			}
		}
		DialogResult dialogResult = _52342103();
		DialogResult dialogResult2 = default;
		if (true)
		{
			dialogResult2 = dialogResult;
			if (-78 - -78 == 0)
			{
			}
		}
		goto IL_0007;
		IL_0007:
		DialogResult result;
		do
		{
			result = dialogResult2;
		}
		while (-70 - -70 != 0);
		return result;
	}

	public static DialogResult _52342103(string _214549101, string _214549102)
	{
		if (-109 + 110 != 0)
		{
			if (-124 + 124 == 0)
			{
				_52342122 = _214549101;
				if (true)
				{
				}
				goto IL_003b;
			}
			goto IL_001a;
		}
		goto IL_0005;
		IL_001a:
		DialogResult dialogResult = default;
		DialogResult result = dialogResult;
		if (50 - 49 == 0)
		{
			goto IL_003b;
		}
		return result;
		IL_003b:
		if (-89 + 89 != 0)
		{
			goto IL_001a;
		}
		_52342121 = _214549102;
		if (true)
		{
		}
		goto IL_0005;
		IL_0005:
		DialogResult dialogResult2;
		do
		{
			dialogResult2 = _52342103();
		}
		while (-18 - -18 != 0);
		dialogResult = dialogResult2;
		if (81 - 80 == 0)
		{
			goto IL_003b;
		}
		goto IL_001a;
	}

	public static DialogResult _52342103(string _140010530, string _140010531, Icon _140010532)
	{
		if (96 - 95 != 0)
		{
			if (-103 + 104 != 0)
			{
				_52342122 = _140010530;
				if (102 - 102 == 0)
				{
					if (39 - 39 != 0)
					{
						goto IL_003a;
					}
					_52342121 = _140010531;
					if (true)
					{
						goto IL_0005;
					}
				}
				goto IL_004b;
			}
			goto IL_0005;
		}
		goto IL_003a;
		IL_0005:
		if (-18 - -18 != 0)
		{
			goto IL_003a;
		}
		_52342124 = _140010532;
		if (true)
		{
		}
		goto IL_004b;
		IL_003a:
		DialogResult dialogResult = default;
		DialogResult result = dialogResult;
		if (-89 + 89 != 0)
		{
			goto IL_0005;
		}
		return result;
		IL_004b:
		do
		{
			DialogResult dialogResult2 = _52342103();
			if (-112 + 113 != 0)
			{
				dialogResult = dialogResult2;
				continue;
			}
			break;
		}
		while (50 - 49 == 0);
		goto IL_003a;
	}

	public static DialogResult _52342103(string _58965192, string _58965193, Icon _58965194, int _58965195)
	{
		if (-104 - -105 != 0)
		{
			if (43 + -43 != 0)
			{
				goto IL_004d;
			}
			_52342122 = _58965192;
			if (95 - 95 == 0)
			{
				if (53 + -53 == 0)
				{
					_52342121 = _58965193;
					if (true)
					{
						if (true)
						{
							_52342119 = _58965195;
							if (-1 - -1 != 0)
							{
							}
							if (-66 - -66 == 0)
							{
								_52342124 = _58965194;
								if (-78 - -78 == 0)
								{
									goto IL_004d;
								}
							}
						}
					}
				}
			}
		}
		goto IL_003c;
		IL_004d:
		DialogResult dialogResult;
		do
		{
			dialogResult = _52342103();
		}
		while (52 - 51 == 0);
		DialogResult dialogResult2 = dialogResult;
		if (-70 - -70 == 0)
		{
		}
		goto IL_003c;
		IL_003c:
		DialogResult result;
		do
		{
			result = dialogResult2;
		}
		while (-22 - -23 == 0);
		return result;
	}

	public static DialogResult _52342103(string _221627370, string _221627371, Icon _221627372, int _221627373, string _221627374)
	{
		if (21 - 21 == 0)
		{
			if (true)
			{
				_52342122 = _221627370;
				if (-82 + 83 != 0)
				{
					if (53 + -53 == 0)
					{
						_52342121 = _221627371;
						if (true)
						{
							if (-1 - -1 != 0)
							{
								goto IL_0005;
							}
							_52342119 = _221627373;
							if (-66 - -66 == 0)
							{
								goto IL_001a;
							}
						}
						goto IL_00b4;
					}
				}
			}
		}
		goto IL_001a;
		IL_0058:
		if (52 - 51 != 0)
		{
			_52342123 = _221627374;
			if (-22 - -23 == 0)
			{
				goto IL_00b4;
			}
		}
		goto IL_0005;
		IL_00b4:
		DialogResult result;
		DialogResult dialogResult = default;
		do
		{
			result = dialogResult;
		}
		while (95 - 95 != 0);
		return result;
		IL_001a:
		if (50 - 49 == 0)
		{
			goto IL_00b4;
		}
		_52342124 = _221627372;
		if (-78 - -78 == 0)
		{
		}
		goto IL_0058;
		IL_0005:
		DialogResult dialogResult2;
		do
		{
			dialogResult2 = _52342103();
		}
		while (-18 - -18 != 0);
		dialogResult = dialogResult2;
		if (43 + -43 == 0)
		{
			goto IL_00b4;
		}
		goto IL_0058;
	}

	public static DialogResult _52342103(string _712383342, string _712383343, Icon _712383344, int _712383345, string _712383346, int _712383347)
	{
		if (123 - 123 == 0)
		{
			if (21 - 21 == 0)
			{
				_52342122 = _712383342;
				if (true)
				{
					if (43 + -43 == 0)
					{
						_52342121 = _712383343;
						if (95 - 95 != 0)
						{
							goto IL_010b;
						}
						if (-1 - -1 != 0)
						{
							goto IL_0005;
						}
						_52342119 = _712383345;
						if (-66 - -66 != 0)
						{
							goto IL_009c;
						}
					}
					goto IL_0030;
				}
				goto IL_0041;
			}
			goto IL_009c;
		}
		goto IL_0005;
		IL_009c:
		DialogResult dialogResult = default;
		DialogResult result = dialogResult;
		if (-19 + 20 == 0)
		{
			goto IL_0041;
		}
		return result;
		IL_0005:
		if (-18 - -18 != 0)
		{
			goto IL_009c;
		}
		_52342125 = _712383347;
		if (true)
		{
		}
		goto IL_010b;
		IL_0041:
		if (-22 - -23 == 0)
		{
			goto IL_009c;
		}
		_52342123 = _712383346;
		if (true)
		{
			goto IL_0005;
		}
		goto IL_0030;
		IL_010b:
		DialogResult dialogResult2 = _52342103();
		if (96 - 95 != 0)
		{
			dialogResult = dialogResult2;
			if (53 + -53 == 0)
			{
				goto IL_009c;
			}
		}
		goto IL_0030;
		IL_0030:
		if (-78 - -78 == 0)
		{
			_52342124 = _712383344;
			if (52 - 51 == 0)
			{
				goto IL_009c;
			}
		}
		goto IL_0041;
	}

	public static DialogResult _52342103()
	{
		bool flag2 = default;
		int num2;
		if (8 - 8 == 0)
		{
			_341060317 obj = new _341060317();
			if (-14 - -15 != 0)
			{
				_52342115 = obj;
				if (32 + -32 == 0)
				{
					string text = _52342121;
					if (-119 + 120 != 0)
					{
						int num;
						if (text == null)
						{
							num = 1;
							if (-30 - -30 != 0)
							{
								goto IL_04f5;
							}
						}
						else
						{
							if (15 - 15 != 0)
							{
								goto IL_0149;
							}
							string text2 = _52342121;
							if (-128 - 127 == 0)
							{
								goto IL_087c;
							}
							int length = text2.Length;
							if (-63 + 64 == 0)
							{
								goto IL_05fa;
							}
							if (-104 + 105 == 0)
							{
								goto IL_0355;
							}
							bool flag = length > 0;
							if (3 - 2 == 0)
							{
								goto IL_0075;
							}
							if (110 - 109 == 0)
							{
								goto IL_019c;
							}
							num = ((!flag) ? 1 : 0);
							if (-(-1) == 0)
							{
								goto IL_05c1;
							}
						}
						flag2 = (byte)num != 0;
						if (47 + -46 != 0)
						{
							bool flag3 = flag2;
							if (-108 + 108 == 0)
							{
								if (!flag3)
								{
									if (22 + -22 != 0)
									{
										goto IL_0005;
									}
									_341060317 obj2 = _52342115;
									if (73 + -73 != 0)
									{
										goto IL_04f5;
									}
									string text3 = _52342121;
									if (-14 + 15 == 0)
									{
										goto IL_03fe;
									}
									obj2.Text = text3;
									if (-14 + 15 == 0)
									{
										goto IL_05fa;
									}
									if (26 + -25 == 0)
									{
										goto IL_02a5;
									}
								}
								string text4 = _52342122;
								if (-122 + 123 == 0)
								{
									goto IL_0139;
								}
								if (text4 == null)
								{
									num2 = 1;
									if (10 + -9 != 0)
									{
										goto IL_06b5;
									}
								}
								else if (-48 - -49 != 0)
								{
									string text5 = _52342122;
									if (32 + -32 != 0)
									{
										goto IL_0050;
									}
									int length2 = text5.Length;
									if (-71 + 72 == 0)
									{
										goto IL_06a0;
									}
									if (-87 + 87 != 0)
									{
										goto IL_03fe;
									}
									bool flag4 = length2 > 0;
									if (-95 + 95 != 0)
									{
										goto IL_03c3;
									}
									if (-51 + 52 == 0)
									{
										goto IL_0711;
									}
									num2 = ((!flag4) ? 1 : 0);
									if (-56 + 56 == 0)
									{
										goto IL_06b5;
									}
								}
								goto IL_05fa;
							}
							goto IL_00af;
						}
						goto IL_0149;
					}
					goto IL_03fe;
				}
				goto IL_087c;
			}
			goto IL_03c3;
		}
		goto IL_06a0;
		IL_0139:
		if (-102 + 102 == 0)
		{
			goto IL_04f5;
		}
		goto IL_0516;
		IL_06b5:
		flag2 = (byte)num2 != 0;
		if (98 - 97 == 0)
		{
			goto IL_00af;
		}
		bool flag5 = flag2;
		if (-63 - -63 != 0)
		{
			goto IL_02a5;
		}
		if (!flag5)
		{
			if (83 - 82 != 0)
			{
				_341060317 obj3 = _52342115;
				if (-37 + 37 == 0)
				{
					Label label = obj3._52342130;
					if (75 - 74 == 0)
					{
						goto IL_05e5;
					}
					string text6 = _52342122;
					if (55 + -55 == 0)
					{
						label.Text = text6;
						if (-19 + 19 != 0)
						{
							goto IL_0355;
						}
						if (65 - 65 != 0)
						{
							goto IL_03fe;
						}
						goto IL_0721;
					}
					goto IL_0005;
				}
			}
			goto IL_0075;
		}
		goto IL_0721;
		IL_06a0:
		_341060317 obj4 = _52342115;
		if (12 - 12 != 0)
		{
			goto IL_05fa;
		}
		if (true)
		{
			ConsoleCancelEventHandler value = obj4._52342110;
			if (-54 + 54 == 0)
			{
				Console.CancelKeyPress += value;
				if (true)
				{
					goto IL_0149;
				}
				goto IL_0669;
			}
			goto IL_026f;
		}
		goto IL_087c;
		IL_0711:
		if (-96 - -96 != 0)
		{
			goto IL_0050;
		}
		goto IL_05c1;
		IL_05c1:
		if (52 - 52 != 0)
		{
			goto IL_03fe;
		}
		Thread.Sleep(100);
		if (50 + -50 == 0)
		{
			goto IL_0139;
		}
		goto IL_0658;
		IL_0050:
		if (-112 + 113 == 0)
		{
			goto IL_0139;
		}
		goto IL_05fa;
		IL_05fa:
		if (true)
		{
			string text7 = _52342121;
			if (true)
			{
				if (-91 + 92 != 0)
				{
					string text8 = _52342122;
					if (-48 + 48 != 0)
					{
						goto IL_0005;
					}
					string message = text7 + ": " + text8;
					if (81 - 80 == 0)
					{
						goto IL_03fe;
					}
					if (6 - 5 == 0)
					{
						goto IL_05c1;
					}
					if (99 + -99 != 0)
					{
						goto IL_04f5;
					}
					EventLog.WriteEntry("Application", message, EventLogEntryType.Error, 1);
					if (111 - 110 == 0)
					{
						goto IL_0355;
					}
				}
			}
			goto IL_0075;
		}
		goto IL_03c3;
		IL_0169:
		bool flag6 = flag2;
		if (-89 + 90 == 0)
		{
			goto IL_060f;
		}
		if (flag6)
		{
			goto IL_0015;
		}
		if (27 + -27 == 0)
		{
			goto IL_026f;
		}
		goto IL_05c1;
		IL_05e5:
		_341060317 obj5 = _52342115;
		if (49 + -48 != 0)
		{
			obj5.ShowDialog();
			if (77 - 77 != 0)
			{
				goto IL_0516;
			}
			if (81 - 80 == 0)
			{
				goto IL_05c1;
			}
			goto IL_03fe;
		}
		goto IL_0075;
		IL_0721:
		string text9 = _52342123;
		if (39 - 38 != 0)
		{
			if (-16 + 16 == 0)
			{
				bool flag7 = text9 == null;
				if (112 - 111 == 0)
				{
					goto IL_0169;
				}
				if (104 - 104 != 0)
				{
					goto IL_0005;
				}
				bool flag8 = !flag7;
				if (86 - 86 != 0)
				{
					goto IL_060f;
				}
				flag2 = flag8;
				if (-116 + 116 != 0)
				{
					goto IL_0669;
				}
				bool flag9 = flag2;
				if (-104 + 105 == 0)
				{
					goto IL_0355;
				}
				if (!flag9)
				{
					if (-21 - -22 == 0)
					{
						goto IL_0005;
					}
					if (-116 - -116 != 0)
					{
						goto IL_019c;
					}
					_52342123 = "&Cancel";
					if (8 + -7 == 0)
					{
						goto IL_04f5;
					}
				}
				int num3 = _52342119;
				if (82 + -82 == 0)
				{
					if (126 + -126 != 0)
					{
						goto IL_05fa;
					}
					bool flag10 = num3 == 0;
					if (66 - 66 != 0)
					{
						goto IL_00af;
					}
					if (true)
					{
						bool flag11 = !flag10;
						if (-65 - -65 == 0)
						{
							flag2 = flag11;
							if (103 + -102 == 0)
							{
								goto IL_03fe;
							}
							bool flag12 = flag2;
							if (22 + -21 == 0)
							{
								goto IL_05fa;
							}
							if (!flag12)
							{
								if (33 + -33 != 0)
								{
									goto IL_0669;
								}
								if (-127 - -127 != 0)
								{
									goto IL_05c1;
								}
								_52342119 = 30;
								if (-39 - -40 == 0)
								{
									goto IL_0050;
								}
							}
							_341060317 obj6 = _52342115;
							if (-113 - -113 != 0)
							{
								goto IL_0669;
							}
							Button button = obj6._52342133;
							if (60 + -59 != 0)
							{
								string text10 = _52342123;
								if (-60 + 60 != 0)
								{
									goto IL_03fe;
								}
								if (-102 + 103 != 0)
								{
									if (-89 + 89 == 0)
									{
										string text11 = _52342119.ToString();
										if (-32 + 33 == 0)
										{
											goto IL_03fe;
										}
										if (103 - 102 == 0)
										{
											goto IL_0159;
										}
										string text12 = text10 + " (" + text11 + ")";
										if (72 + -71 != 0)
										{
											button.Text = text12;
											if (-124 - -124 == 0)
											{
												if (-48 - -49 == 0)
												{
													goto IL_0355;
												}
												if (9 + -9 != 0)
												{
													goto IL_03c3;
												}
												_52342120 = DialogResult.Cancel;
												if (-7 - -8 != 0)
												{
													_341060317 obj7 = _52342115;
													if (-1 - -1 == 0)
													{
														obj7._52342104();
														if (39 - 39 == 0 && -31 - -31 == 0)
														{
															int num4 = _52342125;
															if (15 - 14 == 0)
															{
																goto IL_06a0;
															}
															if (true)
															{
																int num5 = num4 & 0x10000002;
																if (true)
																{
																	if (-57 + 58 != 0)
																	{
																		bool flag13 = num5 == 268435458;
																		if (-4 + 4 != 0)
																		{
																			goto IL_0139;
																		}
																		if (-32 + 32 != 0)
																		{
																			goto IL_0355;
																		}
																		bool flag14 = !flag13;
																		if (-77 - -77 != 0)
																		{
																			goto IL_026f;
																		}
																		flag2 = flag14;
																		if (-105 - -105 != 0)
																		{
																			goto IL_0075;
																		}
																		bool flag15 = flag2;
																		if (85 - 85 != 0)
																		{
																			goto IL_03c3;
																		}
																		if (!flag15)
																		{
																			if (true)
																			{
																				goto IL_0050;
																			}
																			goto IL_060f;
																		}
																	}
																	goto IL_02a5;
																}
																goto IL_0516;
															}
														}
													}
													goto IL_05fa;
												}
												goto IL_0516;
											}
											goto IL_0050;
										}
									}
									goto IL_0169;
								}
							}
						}
						goto IL_0149;
					}
					goto IL_05c1;
				}
			}
			goto IL_087c;
		}
		goto IL_026f;
		IL_04f5:
		if (-70 - -71 == 0)
		{
			goto IL_0005;
		}
		goto IL_0669;
		IL_0149:
		if (-87 + 87 != 0)
		{
			goto IL_0005;
		}
		goto IL_060f;
		IL_0015:
		bool flag17;
		while (true)
		{
			int num6 = _52342125;
			if (50 - 49 == 0)
			{
				break;
			}
			if (105 + -105 == 0)
			{
				int num7 = num6 & 0x10000001;
				if (-51 - -52 != 0)
				{
					if (-103 + 104 == 0)
					{
						break;
					}
					bool flag16 = num7 == 268435457;
					if (true)
					{
						if (122 - 122 != 0)
						{
							goto IL_02a5;
						}
						flag17 = !flag16;
						if (-109 - -109 != 0)
						{
							continue;
						}
						goto IL_0040;
					}
					goto IL_06a0;
				}
				goto IL_0169;
			}
			goto IL_0159;
		}
		goto IL_04f5;
		IL_0075:
		if (102 - 102 == 0)
		{
			goto IL_0005;
		}
		goto IL_0669;
		IL_019c:
		bool flag18 = flag2;
		if (-101 + 102 == 0)
		{
			goto IL_06a0;
		}
		if (!flag18)
		{
			if (-124 + 124 == 0)
			{
				goto IL_0159;
			}
			goto IL_03c3;
		}
		goto IL_0711;
		IL_03c3:
		bool treatControlCAsInput = Console.TreatControlCAsInput;
		if (65 + -64 != 0)
		{
			_52342126 = treatControlCAsInput;
			if (82 - 81 == 0)
			{
				goto IL_05fa;
			}
		}
		goto IL_00af;
		IL_0159:
		if (8 + -8 == 0)
		{
			goto IL_03fe;
		}
		goto IL_05fa;
		IL_026f:
		if (true)
		{
			goto IL_03c3;
		}
		goto IL_0711;
		IL_087c:
		if (99 + -99 != 0)
		{
			goto IL_026f;
		}
		goto IL_06a0;
		IL_0005:
		if (-18 - -18 != 0)
		{
			goto IL_00af;
		}
		goto IL_02a5;
		IL_0355:
		bool flag19 = flag2;
		if (true)
		{
			if (flag19)
			{
				goto IL_0516;
			}
			if (21 - 20 == 0)
			{
				goto IL_0005;
			}
			goto IL_05e5;
		}
		goto IL_06a0;
		IL_00af:
		if (-32 - -33 == 0)
		{
			goto IL_0005;
		}
		Console.TreatControlCAsInput = false;
		if (-0 != 0)
		{
			goto IL_03fe;
		}
		goto IL_087c;
		IL_0516:
		if (-26 - -27 == 0)
		{
			goto IL_03c3;
		}
		goto IL_0669;
		IL_02a5:
		int num8 = _52342125;
		if (9 - 8 == 0)
		{
			goto IL_0139;
		}
		if (true)
		{
			int num9 = num8 & 0x10000004;
			if (107 - 106 == 0)
			{
				goto IL_0139;
			}
			if (-87 + 88 == 0)
			{
				goto IL_026f;
			}
			bool flag20 = num9 == 268435460;
			if (27 + -26 == 0)
			{
				goto IL_0169;
			}
			if (true)
			{
				bool flag21 = !flag20;
				if (true)
				{
					flag2 = flag21;
					if (12 - 12 == 0)
					{
						goto IL_0169;
					}
				}
				goto IL_03fe;
			}
		}
		goto IL_0669;
		IL_0669:
		bool flag22 = _52342129;
		if (-13 + 13 == 0)
		{
			if (103 + -102 == 0)
			{
				goto IL_04f5;
			}
			bool flag23 = !flag22;
			if (true)
			{
				flag2 = flag23;
				if (true)
				{
					goto IL_019c;
				}
				goto IL_03c3;
			}
			goto IL_060f;
		}
		goto IL_0005;
		IL_0658:
		DialogResult dialogResult = default;
		DialogResult result = dialogResult;
		if (61 - 61 != 0)
		{
			goto IL_0139;
		}
		return result;
		IL_03fe:
		DialogResult dialogResult2;
		do
		{
			dialogResult2 = _52342120;
		}
		while (88 - 87 == 0);
		dialogResult = dialogResult2;
		if (68 + -67 != 0)
		{
			goto IL_0658;
		}
		goto IL_0149;
		IL_0040:
		flag2 = flag17;
		if (-89 + 89 != 0)
		{
			goto IL_019c;
		}
		goto IL_0355;
		IL_060f:
		if (-47 - -47 == 0)
		{
			goto IL_0015;
		}
		goto IL_00af;
	}

	private void _52342104()
	{
		if (-78 + 78 == 0)
		{
			System.Timers.Timer timer = new System.Timers.Timer();
			if (-36 - -36 == 0)
			{
				_52342116 = timer;
				if (-71 - -72 == 0)
				{
					goto IL_0082;
				}
				System.Timers.Timer timer2 = _52342116;
				if (65 - 65 == 0)
				{
					if (77 + -76 == 0)
					{
						goto IL_0082;
					}
					timer2.Interval = 1000.0;
					if (46 - 46 != 0)
					{
						goto IL_01d0;
					}
					if (-87 - -87 != 0)
					{
						goto IL_0171;
					}
					System.Timers.Timer timer3 = _52342116;
					if (-33 + 33 != 0)
					{
						goto IL_00e7;
					}
					if (-48 - -49 != 0)
					{
						timer3.Enabled = true;
						if (-105 - -105 != 0)
						{
							goto IL_01d0;
						}
						if (-56 - -57 != 0)
						{
							System.Timers.Timer timer4 = _52342116;
							if (true)
							{
								timer4.Start();
								if (-87 + 87 == 0)
								{
									if (122 - 122 == 0)
									{
										System.Timers.Timer timer5 = _52342116;
										if (21 - 20 == 0)
										{
											goto IL_0171;
										}
										if (27 + -26 != 0)
										{
											if (-102 + 102 == 0)
											{
												ElapsedEventHandler value = _52342109;
												if (39 - 39 == 0)
												{
													timer5.Elapsed += value;
													if (true)
													{
													}
												}
												goto IL_01d0;
											}
										}
									}
									goto IL_002f;
								}
								goto IL_0171;
							}
							goto IL_02b8;
						}
					}
				}
			}
			goto IL_0059;
		}
		goto IL_001f;
		IL_0082:
		System.Timers.Timer timer6 = _52342117;
		if (102 - 102 != 0)
		{
			goto IL_00c3;
		}
		if (-48 + 48 != 0)
		{
			goto IL_0044;
		}
		timer6.Enabled = true;
		if (115 + -115 == 0)
		{
			goto IL_001f;
		}
		goto IL_01d0;
		IL_00e7:
		System.Timers.Timer timer7 = _52342117;
		if (-87 + 88 == 0)
		{
			goto IL_0059;
		}
		timer7.Start();
		if (-0 == 0)
		{
		}
		goto IL_00c3;
		IL_0059:
		System.Timers.Timer timer8 = new System.Timers.Timer();
		if (-112 + 113 == 0)
		{
			goto IL_00e7;
		}
		_52342117 = timer8;
		if (-(-1) != 0)
		{
			goto IL_002f;
		}
		goto IL_01d0;
		IL_00c3:
		if (-32 - -33 == 0)
		{
			goto IL_002f;
		}
		goto IL_0044;
		IL_002f:
		System.Timers.Timer timer9 = _52342117;
		if (81 - 80 != 0)
		{
			if (-18 - -18 != 0)
			{
				goto IL_02b8;
			}
			timer9.Interval = 2000.0;
			if (85 - 85 != 0)
			{
				goto IL_001f;
			}
			goto IL_0171;
		}
		goto IL_01d0;
		IL_02b8:
		if (8 - 7 == 0)
		{
			goto IL_0059;
		}
		return;
		IL_01d0:
		if (true)
		{
			goto IL_0059;
		}
		goto IL_00c3;
		IL_0171:
		if (8 + -8 == 0)
		{
			goto IL_0082;
		}
		goto IL_01d0;
		IL_001f:
		if (50 - 49 == 0)
		{
			goto IL_0044;
		}
		goto IL_00e7;
		IL_0044:
		System.Timers.Timer timer10 = _52342117;
		if (-89 + 89 != 0)
		{
			goto IL_002f;
		}
		if (99 + -99 == 0)
		{
			if (126 - 125 == 0)
			{
				goto IL_00e7;
			}
			ElapsedEventHandler value2 = _52342111;
			if (-103 + 104 != 0)
			{
				timer10.Elapsed += value2;
				if (-101 + 102 == 0)
				{
					goto IL_001f;
				}
				goto IL_02b8;
			}
		}
		goto IL_0171;
	}

	private void _52342105(object _151256016, EventArgs _151256017)
	{
		if (-89 + 89 != 0)
		{
		}
		while (50 - 49 != 0)
		{
			_52342113();
			if (-18 - -18 == 0)
			{
				break;
			}
		}
		while (81 - 80 == 0)
		{
		}
	}

	private void _52342106(object _207203918, PaintEventArgs _207203919)
	{
		bool flag2 = default;
		if (21 - 20 != 0)
		{
			Icon icon = _52342124;
			if (-48 + 48 == 0)
			{
				if (85 - 85 != 0)
				{
					goto IL_001a;
				}
				bool flag = icon == null;
				if (true)
				{
					flag2 = flag;
					if (15 - 14 == 0)
					{
						goto IL_001a;
					}
				}
			}
			goto IL_0050;
		}
		goto IL_002b;
		IL_001a:
		while (true)
		{
			if (50 - 49 == 0)
			{
				continue;
			}
			Graphics graphics = _207203919.Graphics;
			if (-89 + 89 != 0)
			{
				continue;
			}
			Icon icon2 = _52342124;
			if (102 - 102 != 0)
			{
				break;
			}
			if (true)
			{
				if (-18 - -18 == 0)
				{
					graphics.DrawIcon(icon2, 20, 20);
					if (-87 + 88 == 0)
					{
						continue;
					}
				}
			}
			goto IL_002b;
		}
		goto IL_0050;
		IL_002b:
		if (81 - 80 == 0)
		{
			goto IL_0050;
		}
		return;
		IL_0050:
		bool flag3;
		do
		{
			flag3 = flag2;
		}
		while (-112 + 113 == 0);
		if (!flag3)
		{
			if (39 - 39 == 0)
			{
			}
			goto IL_001a;
		}
	}

	private void _52342107(object _329293897, EventArgs _329293898)
	{
		Size size = default;
		Size size2 = default;
		bool flag2 = default;
		if (-102 - -103 != 0)
		{
			System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
			if (-100 + 100 == 0)
			{
				_52342118 = timer;
				if (2 + -2 != 0)
				{
					goto IL_03bd;
				}
				System.Windows.Forms.Timer timer2 = _52342118;
				if (-3 - -3 == 0)
				{
					if (-19 - -19 != 0)
					{
						goto IL_0038;
					}
					timer2.Interval = 500;
					if (102 + -102 == 0)
					{
						if (58 - 58 != 0)
						{
							goto IL_030e;
						}
						System.Windows.Forms.Timer timer3 = _52342118;
						if (126 + -126 == 0)
						{
							if (-60 - -61 != 0)
							{
								timer3.Enabled = true;
								if (-76 + 77 == 0)
								{
									goto IL_0168;
								}
								if (35 + -35 != 0)
								{
									goto IL_0548;
								}
								System.Windows.Forms.Timer timer4 = _52342118;
								if (-42 - -43 == 0)
								{
									goto IL_029b;
								}
								timer4.Start();
								if (83 + -83 == 0 && 18 - 18 == 0)
								{
									System.Windows.Forms.Timer timer5 = _52342118;
									if (82 - 82 == 0)
									{
										if (-4 + 4 != 0)
										{
											goto IL_01da;
										}
										if (16 - 15 == 0)
										{
											goto IL_0415;
										}
										EventHandler value = _52342114;
										if (115 + -115 != 0)
										{
											goto IL_0742;
										}
										timer5.Tick += value;
										if (-14 - -15 == 0)
										{
											goto IL_0157;
										}
										if (63 + -63 == 0)
										{
											if (-125 - -125 != 0)
											{
												goto IL_030e;
											}
											if (8 - 8 == 0)
											{
												if (true)
												{
													size = new Size(300, 150);
													if (87 + -87 != 0)
													{
														goto IL_0038;
													}
													if (-7 + 8 == 0)
													{
														goto IL_018c;
													}
													if (68 + -68 == 0)
													{
														if (71 - 71 != 0)
														{
															goto IL_0238;
														}
														if (89 - 89 == 0)
														{
															size2 = new Size(0, 0);
															if (99 + -99 == 0)
															{
																if (-44 - -44 != 0)
																{
																	goto IL_09ca;
																}
																Icon icon = _52342124;
																if (-7 + 7 != 0)
																{
																	goto IL_0742;
																}
																if (92 - 91 == 0)
																{
																	goto IL_018c;
																}
																bool flag = icon == null;
																if (-73 + 73 == 0)
																{
																	flag2 = flag;
																	if (-9 - -9 == 0)
																	{
																		bool flag3 = flag2;
																		if (-59 + 60 == 0)
																		{
																			goto IL_03bd;
																		}
																		if (flag3)
																		{
																			goto IL_0b2b;
																		}
																		if (-14 + 15 == 0)
																		{
																			goto IL_0548;
																		}
																		if (43 + -42 == 0)
																		{
																			goto IL_018c;
																		}
																		_341060317 obj = _52342115;
																		if (-14 + 15 != 0)
																		{
																			if (26 + -25 == 0)
																			{
																				goto IL_0415;
																			}
																			if (true)
																			{
																				PaintEventHandler value2 = _52342106;
																				if (32 + -32 == 0)
																				{
																					obj.Paint += value2;
																					if (-122 + 123 == 0)
																					{
																						goto IL_08da;
																					}
																					if (-118 - -118 != 0)
																					{
																						goto IL_0732;
																					}
																					Icon icon2 = _52342124;
																					if (3 + -2 != 0)
																					{
																						Size size3 = icon2.Size;
																						if (-18 + 19 != 0)
																						{
																							size2 = size3;
																							if (94 + -93 != 0)
																							{
																								if (-123 + 124 == 0)
																								{
																									goto IL_00ff;
																								}
																								goto IL_0b2b;
																							}
																							goto IL_04e9;
																						}
																						goto IL_06d5;
																					}
																				}
																				goto IL_0742;
																			}
																			goto IL_08da;
																		}
																	}
																	goto IL_04b0;
																}
															}
															goto IL_06d5;
														}
													}
													goto IL_01da;
												}
												goto IL_0415;
											}
										}
									}
									goto IL_04e9;
								}
							}
							goto IL_018c;
						}
						goto IL_06d5;
					}
					goto IL_04b0;
				}
				goto IL_0732;
			}
			goto IL_00ff;
		}
		goto IL_0415;
		IL_04b0:
		bool flag4 = flag2;
		if (68 + -67 != 0)
		{
			if (!flag4)
			{
				if (115 + -115 == 0)
				{
					goto IL_0168;
				}
				goto IL_0415;
			}
			goto IL_09ca;
		}
		goto IL_0365;
		IL_018c:
		_341060317 obj2 = _52342115;
		if (-105 - -105 != 0)
		{
			goto IL_0742;
		}
		obj2.CenterToScreen();
		if (-1 - -1 == 0)
		{
			goto IL_0028;
		}
		goto IL_0238;
		IL_030e:
		int num;
		while (-123 - -124 != 0)
		{
			num = size2.Height;
			if (86 - 86 == 0)
			{
				if (82 + -82 != 0)
				{
					continue;
				}
				goto IL_0579;
			}
		}
		goto IL_059d;
		IL_0168:
		if (-89 + 90 == 0)
		{
			goto IL_08da;
		}
		int num3 = default;
		int num2 = num3;
		if (46 - 46 != 0)
		{
			goto IL_018c;
		}
		size.Width = num2;
		if (55 + -55 == 0)
		{
			goto IL_01da;
		}
		goto IL_0742;
		IL_01ea:
		int num4;
		flag2 = (byte)num4 != 0;
		if (-33 + 33 != 0)
		{
			goto IL_04b0;
		}
		goto IL_08da;
		IL_0157:
		num4 = 1;
		if (8 + -8 == 0)
		{
			goto IL_01ea;
		}
		goto IL_09ca;
		IL_08da:
		bool flag5;
		do
		{
			flag5 = flag2;
		}
		while (-5 - -6 == 0);
		if (flag5)
		{
			goto IL_03bd;
		}
		if (99 + -99 != 0)
		{
			goto IL_01da;
		}
		goto IL_0944;
		IL_04e9:
		int num5 = num3;
		if (-70 - -71 != 0)
		{
			if (6 - 5 != 0)
			{
				int num6 = size2.Width;
				if (-48 + 48 != 0)
				{
					goto IL_0238;
				}
				if (-71 - -72 != 0)
				{
					int num7 = num6 + 20;
					if (99 + -99 != 0)
					{
						goto IL_04b0;
					}
					int num8 = num5 + num7;
					if (-47 - -47 != 0)
					{
						goto IL_029b;
					}
					num3 = num8;
					if (98 - 97 != 0)
					{
						goto IL_0742;
					}
				}
				goto IL_0415;
			}
			goto IL_018c;
		}
		goto IL_0157;
		IL_0238:
		_341060317 obj3 = _52342115;
		if (-87 - -87 != 0)
		{
			goto IL_04e9;
		}
		Size size4 = size;
		if (127 + -126 == 0)
		{
			goto IL_018c;
		}
		obj3.Size = size4;
		if (113 - 112 == 0)
		{
			goto IL_0168;
		}
		goto IL_0344;
		IL_01da:
		if (-0 != 0)
		{
			goto IL_08b2;
		}
		goto IL_09ca;
		IL_08b2:
		int num11 = default;
		if (-7 - -8 != 0)
		{
			int num9 = size.Height;
			if (-104 + 105 != 0)
			{
				int num10 = num11;
				if (88 - 87 == 0)
				{
					goto IL_0157;
				}
				bool flag6 = num9 < num10;
				if (-69 - -70 != 0)
				{
					if (-103 + 104 == 0)
					{
						goto IL_00ff;
					}
					bool flag7 = !flag6;
					if (122 - 122 == 0)
					{
						flag2 = flag7;
						if (true)
						{
							goto IL_029b;
						}
						goto IL_09ca;
					}
					goto IL_0732;
				}
				goto IL_0548;
			}
			goto IL_0742;
		}
		goto IL_04e9;
		IL_0460:
		_341060317 obj4 = _52342115;
		if (-32 + 33 != 0)
		{
			Button button = obj4._52342133;
			if (true)
			{
				if (37 - 37 != 0)
				{
					goto IL_04b0;
				}
				int num12 = size.Width;
				if (8 + -7 != 0)
				{
					_341060317 obj5 = _52342115;
					if (85 - 85 != 0)
					{
						goto IL_08da;
					}
					Button button2 = obj5._52342133;
					if (115 + -114 != 0)
					{
						int num13 = button2.Width;
						if (-35 + 36 != 0)
						{
							if (-112 + 113 == 0)
							{
								goto IL_0038;
							}
							int num14 = num13 + 20;
							if (-120 - -121 == 0)
							{
								goto IL_01da;
							}
							int num15 = num12 - num14;
							if (-4 + 4 != 0)
							{
								goto IL_0742;
							}
							if (true)
							{
								Point location = new Point(num15, 14);
								if (-31 - -31 == 0)
								{
									button.Location = location;
									if (126 - 125 == 0)
									{
										goto IL_030e;
									}
									goto IL_0365;
								}
								goto IL_04b0;
							}
							goto IL_06d5;
						}
					}
				}
			}
			goto IL_059d;
		}
		goto IL_0157;
		IL_0038:
		if (-89 + 89 == 0)
		{
			goto IL_0238;
		}
		goto IL_0415;
		IL_07ed:
		bool flag8;
		flag2 = flag8;
		if (75 - 74 == 0)
		{
			goto IL_018c;
		}
		goto IL_04b0;
		IL_0732:
		if (104 - 104 != 0)
		{
			goto IL_0344;
		}
		goto IL_059d;
		IL_0028:
		if (81 - 80 == 0)
		{
			goto IL_0344;
		}
		return;
		IL_0b2b:
		Size size5 = default;
		if (true)
		{
			Screen primaryScreen = Screen.PrimaryScreen;
			if (17 + -17 == 0)
			{
				Rectangle workingArea = primaryScreen.WorkingArea;
				if (-37 + 37 == 0)
				{
					Rectangle rectangle = workingArea;
					if (-78 - -79 != 0)
					{
						if (43 + -42 == 0)
						{
							goto IL_0344;
						}
						int num16 = rectangle.Width;
						if (107 - 106 == 0)
						{
							goto IL_059d;
						}
						if (-96 - -96 != 0)
						{
							goto IL_0365;
						}
						int num17 = num16 * 3;
						if (87 - 86 == 0)
						{
							goto IL_01da;
						}
						if (-94 - -95 == 0)
						{
							goto IL_04e9;
						}
						int num18 = num17 / 5;
						if (12 - 12 != 0)
						{
							goto IL_06d5;
						}
						if (-32 + 32 != 0)
						{
							goto IL_09ca;
						}
						size5 = new Size(num18, 0);
						if (27 + -27 == 0)
						{
							if (-21 + 22 == 0)
							{
								goto IL_09ca;
							}
							_341060317 obj6 = _52342115;
							if (12 - 12 != 0)
							{
								goto IL_059d;
							}
							Label label = obj6._52342130;
							if (50 + -50 != 0)
							{
								goto IL_03bd;
							}
							Size proposedSize = size5;
							if (-56 + 56 != 0)
							{
								goto IL_04b0;
							}
							Size preferredSize = label.GetPreferredSize(proposedSize);
							if (-47 - -47 != 0)
							{
								goto IL_018c;
							}
							size5 = preferredSize;
							if (49 + -48 == 0)
							{
								goto IL_0944;
							}
							if (-95 + 95 != 0)
							{
								goto IL_0475;
							}
							int num19 = size5.Width;
							if (-51 + 52 == 0)
							{
								goto IL_0028;
							}
							if (-73 - -73 != 0)
							{
								goto IL_0038;
							}
							int num20 = num19 + 12;
							if (83 - 82 == 0)
							{
								goto IL_0548;
							}
							if (52 - 52 != 0)
							{
								goto IL_0238;
							}
							int num21 = num20 + 12;
							if (-13 + 13 != 0)
							{
								goto IL_08b2;
							}
							num3 = num21;
							if (81 - 80 != 0)
							{
								if (-56 + 56 == 0)
								{
									int num22 = size2.Width;
									if (-26 - -27 == 0)
									{
										goto IL_04e9;
									}
									if (61 - 61 == 0)
									{
										bool flag9 = num22 > 0;
										if (90 + -90 == 0)
										{
											if (35 + -35 == 0)
											{
												bool flag10 = !flag9;
												if (-63 - -63 == 0)
												{
													flag2 = flag10;
													if (true)
													{
														goto IL_0415;
													}
													goto IL_04b0;
												}
												goto IL_0038;
											}
											goto IL_018c;
										}
									}
								}
								goto IL_0460;
							}
						}
					}
					goto IL_0168;
				}
			}
			goto IL_029b;
		}
		goto IL_0344;
		IL_029b:
		bool flag11 = flag2;
		if (true)
		{
			if (flag11)
			{
				goto IL_0238;
			}
			if (19 - 19 == 0)
			{
				goto IL_00ff;
			}
		}
		goto IL_0415;
		IL_0415:
		while (true)
		{
			bool flag12 = flag2;
			if (105 + -105 != 0)
			{
				break;
			}
			if (!flag12)
			{
				if (-39 - -40 == 0)
				{
					continue;
				}
				goto IL_04e9;
			}
			goto IL_0742;
		}
		goto IL_09ca;
		IL_00ff:
		if (21 - 20 == 0)
		{
			goto IL_04e9;
		}
		int num23 = num11;
		if (true)
		{
			size.Height = num23;
			if (65 - 65 == 0)
			{
				goto IL_0038;
			}
			goto IL_0157;
		}
		goto IL_0475;
		IL_0475:
		if (-116 - -116 == 0)
		{
			int num24 = size2.Width;
			if (110 + -110 == 0)
			{
				if (-19 + 19 == 0)
				{
					if (num24 <= 0)
					{
						goto IL_0157;
					}
					if (-102 + 102 == 0)
					{
						goto IL_030e;
					}
					goto IL_0344;
				}
				goto IL_0038;
			}
		}
		goto IL_04b0;
		IL_09ca:
		if (-33 + 33 == 0)
		{
			if (-78 + 78 == 0)
			{
				int num25 = size5.Height;
				if (-32 - -33 == 0)
				{
					goto IL_06d5;
				}
				int num26 = 20 + num25;
				if (-30 + 30 != 0)
				{
					goto IL_029b;
				}
				if (112 - 111 != 0)
				{
					int num27 = num26 + 14;
					if (-16 + 16 == 0)
					{
						if (92 + -91 == 0)
						{
							goto IL_0028;
						}
						int num28 = num27 + 46;
						if (-89 + 90 != 0)
						{
							num11 = num28;
							if (-87 + 87 != 0)
							{
								goto IL_0157;
							}
							goto IL_08b2;
						}
						goto IL_0238;
					}
					goto IL_059d;
				}
				goto IL_0732;
			}
			goto IL_0365;
		}
		goto IL_0415;
		IL_0579:
		bool flag13 = num > 0;
		if (-21 - -22 != 0)
		{
			if (-101 + 102 != 0)
			{
				num4 = ((!flag13) ? 1 : 0);
				if (-48 + 48 != 0)
				{
					goto IL_09ca;
				}
				goto IL_01ea;
			}
		}
		goto IL_04b0;
		IL_0742:
		while (10 + -9 != 0)
		{
			int num29 = size.Width;
			if (102 - 102 != 0)
			{
				goto IL_0238;
			}
			int num30 = num3;
			if (-(-1) != 0)
			{
				bool flag14 = num29 < num30;
				if (-87 + 88 == 0)
				{
					goto IL_03bd;
				}
				if (27 + -26 != 0)
				{
					flag8 = !flag14;
					if (-18 - -18 != 0)
					{
						continue;
					}
					goto IL_07ed;
				}
				goto IL_030e;
			}
			goto IL_0944;
		}
		goto IL_0475;
		IL_0344:
		if (21 + -21 == 0)
		{
		}
		goto IL_0475;
		IL_059d:
		_341060317 obj7 = _52342115;
		if (-113 - -113 == 0)
		{
			Label label2 = obj7._52342130;
			if (-36 - -36 != 0)
			{
				goto IL_0038;
			}
			Size maximumSize = size5;
			if (-97 + 97 != 0)
			{
				goto IL_0460;
			}
			label2.MaximumSize = maximumSize;
			if (72 + -71 == 0)
			{
				goto IL_0238;
			}
		}
		goto IL_06d5;
		IL_0548:
		if (66 - 66 == 0)
		{
			goto IL_03bd;
		}
		goto IL_04e9;
		IL_03bd:
		_341060317 obj8 = _52342115;
		if (95 + -95 == 0)
		{
			Label label3 = obj8._52342130;
			if (-93 + 94 != 0)
			{
				Size size6 = size5;
				if (-28 - -28 == 0)
				{
					label3.Size = size6;
					if (-48 - -49 == 0)
					{
						goto IL_04e9;
					}
					goto IL_0732;
				}
				goto IL_0415;
			}
		}
		goto IL_0028;
		IL_0944:
		_341060317 obj9 = _52342115;
		if (-106 - -107 != 0)
		{
			Label label4 = obj9._52342130;
			if (-56 - -57 == 0)
			{
				goto IL_0742;
			}
			if (39 - 38 != 0)
			{
				int num31 = size2.Width;
				if (126 + -126 != 0)
				{
					goto IL_0732;
				}
				if (-(-1) == 0)
				{
					goto IL_0038;
				}
				int num32 = num31 + 24;
				if (39 - 39 != 0)
				{
					goto IL_0365;
				}
				if (22 + -21 == 0)
				{
					goto IL_018c;
				}
				Point location2 = new Point(num32, 28);
				if (103 + -102 == 0)
				{
					goto IL_01da;
				}
				label4.Location = location2;
				if (15 - 14 == 0)
				{
					goto IL_029b;
				}
			}
			goto IL_0548;
		}
		goto IL_029b;
		IL_06d5:
		if (-116 + 116 != 0)
		{
			goto IL_0238;
		}
		goto IL_0460;
		IL_0365:
		if (true)
		{
			goto IL_018c;
		}
		goto IL_04b0;
	}

	private void _52342108(string _585329160)
	{
		_341060318 obj3 = default;
		if (107 - 106 != 0)
		{
			_341060317 obj = _52342115;
			if (-88 - -89 != 0)
			{
				Button button = obj._52342133;
				if (-57 + 58 != 0)
				{
					bool invokeRequired = button.InvokeRequired;
					if (103 - 102 == 0)
					{
						goto IL_00ad;
					}
					if (-54 + 54 == 0)
					{
						bool flag = !invokeRequired;
						if (-108 - -108 != 0)
						{
							return;
						}
						bool flag2 = flag;
						if (31 - 30 == 0)
						{
							goto IL_009c;
						}
						bool flag3 = flag2;
						if (-101 + 102 == 0)
						{
							goto IL_00ad;
						}
						if (!flag3)
						{
							if (-13 + 14 != 0 && -105 - -105 == 0)
							{
								if (99 + -99 != 0)
								{
									goto IL_003f;
								}
								if (-91 + 92 != 0)
								{
									_341060318 obj2 = _52342108;
									if (-89 + 90 == 0)
									{
										goto IL_00df;
									}
									obj3 = obj2;
									if (-87 + 87 == 0)
									{
										goto IL_009c;
									}
								}
								goto IL_0075;
							}
							goto IL_0018;
						}
					}
					goto IL_00df;
				}
				goto IL_003f;
			}
		}
		goto IL_009c;
		IL_00ad:
		if (-32 - -33 == 0)
		{
			goto IL_003f;
		}
		return;
		IL_003f:
		if (-89 + 89 == 0)
		{
		}
		goto IL_00ad;
		IL_009c:
		if (true)
		{
			_341060318 method = obj3;
			if (true)
			{
				if (122 - 122 != 0)
				{
					goto IL_003f;
				}
				object[] array = new object[1];
				if (39 - 39 == 0)
				{
					object[] array2 = array;
					if (15 - 14 != 0)
					{
						if (true)
						{
							if (true)
							{
								if (-102 + 102 == 0)
								{
									array2[0] = _585329160;
									if (81 - 80 != 0)
									{
										if (-18 - -18 != 0)
										{
											return;
										}
										Invoke(method, array2);
										if (-39 + 40 == 0)
										{
											return;
										}
										if (85 - 85 == 0)
										{
											goto IL_0075;
										}
									}
									goto IL_0018;
								}
								goto IL_003f;
							}
						}
						goto IL_00df;
					}
				}
			}
		}
		goto IL_0075;
		IL_0075:
		if (102 - 102 != 0)
		{
			goto IL_003f;
		}
		return;
		IL_00df:
		if (-48 + 48 == 0)
		{
			goto IL_0018;
		}
		goto IL_0075;
		IL_0018:
		while (true)
		{
			_341060317 obj4 = _52342115;
			if (50 - 49 == 0)
			{
				break;
			}
			Button button2 = obj4._52342133;
			if (8 + -8 == 0)
			{
				if (-87 + 88 == 0)
				{
					return;
				}
				button2.Text = _585329160;
				if (-102 + 103 == 0)
				{
					continue;
				}
				goto IL_003f;
			}
			goto IL_00ad;
		}
		goto IL_009c;
	}

	private void _52342109(object _567927328, ElapsedEventArgs _567927329)
	{
		bool flag3 = default;
		if (-19 + 19 == 0)
		{
			int num = _52342119;
			if (19 - 19 == 0)
			{
				if (37 + -36 != 0)
				{
					int num2 = num - 1;
					if (9 - 8 != 0)
					{
						_52342119 = num2;
						if (2 + -1 == 0)
						{
							goto IL_028f;
						}
						int num3 = _52342127;
						if (42 + -42 == 0)
						{
							if (-36 - -36 == 0)
							{
								bool flag = num3 == 0;
								if (35 - 35 != 0)
								{
									goto IL_0304;
								}
								if (-95 - -95 == 0)
								{
									bool flag2 = !flag;
									if (-89 - -89 != 0)
									{
										goto IL_03e9;
									}
									flag3 = flag2;
									if (-104 + 105 == 0)
									{
										goto IL_02d2;
									}
									bool flag4 = flag3;
									if (-84 + 85 != 0)
									{
										if (flag4)
										{
											int num4 = _52342119;
											if (true)
											{
												if (126 + -126 != 0)
												{
													goto IL_003e;
												}
												bool flag5 = num4 > 0;
												if (66 - 66 == 0)
												{
													if (22 + -21 != 0)
													{
														bool flag6 = !flag5;
														if (103 + -102 != 0)
														{
															flag3 = flag6;
															if (86 - 86 != 0)
															{
																goto IL_02d2;
															}
															bool flag7 = flag3;
															if (-32 + 33 != 0)
															{
																if (flag7)
																{
																	goto IL_02d2;
																}
																if (72 + -71 == 0)
																{
																	goto IL_0473;
																}
																if (-31 - -31 != 0)
																{
																	goto IL_03e9;
																}
																int num5 = _52342125;
																if (61 - 61 != 0)
																{
																	return;
																}
																if (true)
																{
																	int num6 = num5 & 0x10000001;
																	if (-32 + 32 == 0)
																	{
																		if (-77 - -77 != 0)
																		{
																			goto IL_007d;
																		}
																		bool flag8 = num6 == 268435457;
																		if (-113 - -113 != 0)
																		{
																			goto IL_00b7;
																		}
																		if (51 - 50 == 0)
																		{
																			goto IL_003e;
																		}
																		bool flag9 = !flag8;
																		if (111 - 110 == 0)
																		{
																			goto IL_0268;
																		}
																		flag3 = flag9;
																		if (9 - 8 != 0)
																		{
																			bool flag10 = flag3;
																			if (-91 + 92 != 0)
																			{
																				if (flag10)
																				{
																					goto IL_00b7;
																				}
																				if (-93 + 93 == 0)
																				{
																					goto IL_028f;
																				}
																			}
																			goto IL_0257;
																		}
																	}
																	goto IL_01ce;
																}
															}
														}
														goto IL_0268;
													}
													goto IL_0257;
												}
												goto IL_011b;
											}
										}
										else
										{
											if (107 - 106 == 0)
											{
												goto IL_003e;
											}
											if (-78 - -79 == 0)
											{
												goto IL_0257;
											}
											if (-47 - -47 != 0)
											{
												goto IL_011b;
											}
											_52342120 = DialogResult.OK;
											if (true)
											{
												if (52 - 52 == 0)
												{
													_52342113();
													if (27 + -27 != 0)
													{
														goto IL_00b7;
													}
													if (-70 - -70 != 0)
													{
														goto IL_01ce;
													}
													if (-16 + 16 == 0)
													{
														_52342129 = true;
														if (true)
														{
															return;
														}
														goto IL_0304;
													}
												}
												goto IL_02d2;
											}
										}
										goto IL_0473;
									}
								}
								goto IL_007d;
							}
							goto IL_07a6;
						}
					}
					goto IL_03e9;
				}
				goto IL_003e;
			}
			goto IL_02d2;
		}
		goto IL_0473;
		IL_011b:
		if (99 + -99 != 0)
		{
			goto IL_03aa;
		}
		return;
		IL_0268:
		if (-54 + 54 == 0)
		{
			goto IL_00b7;
		}
		goto IL_07a6;
		IL_07a6:
		if (63 - 63 == 0)
		{
			_52342128 = true;
			if (-87 + 88 == 0)
			{
				return;
			}
			goto IL_0257;
		}
		goto IL_0304;
		IL_028f:
		if (107 - 106 == 0)
		{
			goto IL_0452;
		}
		string text = _52342123;
		if (65 + -64 != 0)
		{
			if (true)
			{
				if (27 + -26 == 0)
				{
					goto IL_0304;
				}
				string text2 = _52342119.ToString();
				if (82 - 81 != 0)
				{
					if (-89 + 90 == 0)
					{
						return;
					}
					string text3 = text + " (" + text2 + ")";
					if (-108 - -108 != 0)
					{
						goto IL_01ce;
					}
					_52342108(text3);
					if (true)
					{
						goto IL_0268;
					}
					goto IL_02d2;
				}
				return;
			}
			goto IL_03aa;
		}
		goto IL_0257;
		IL_0304:
		bool flag11 = flag3;
		if (true)
		{
			if (flag11)
			{
				goto IL_011b;
			}
			if (true)
			{
			}
			goto IL_034d;
		}
		goto IL_03e9;
		IL_03aa:
		TextWriter textWriter;
		TextWriter textWriter2 = default;
		string[] array2;
		while (true)
		{
			textWriter = textWriter2;
			if (-109 - -109 != 0)
			{
				break;
			}
			if (105 + -105 == 0)
			{
				string[] array = new string[6];
				if (-102 + 102 != 0)
				{
					goto IL_0304;
				}
				array2 = array;
				if (87 - 86 != 0)
				{
					if (28 - 27 == 0)
					{
						goto IL_0473;
					}
					if (81 - 80 == 0)
					{
						goto IL_003e;
					}
					string text4 = _52342121;
					if (-26 - -27 != 0)
					{
						array2[0] = text4;
						if (8 + -8 != 0)
						{
							goto IL_00b7;
						}
						if (-65 + 65 != 0)
						{
							return;
						}
						if (true)
						{
							if (39 - 39 == 0)
							{
								array2[1] = ": ";
								if (103 + -102 == 0)
								{
									goto IL_00b7;
								}
								if (15 - 14 == 0)
								{
									goto IL_011b;
								}
								if (-124 + 124 == 0)
								{
									string text5 = _52342122;
									if (-102 + 103 == 0)
									{
										break;
									}
									array2[2] = text5;
									if (-25 + 26 == 0)
									{
										goto IL_0304;
									}
									if (-8 + 8 == 0)
									{
										if (88 - 87 == 0)
										{
											goto IL_0473;
										}
										if (-70 - -71 != 0)
										{
											array2[3] = " (";
											if (103 - 102 == 0)
											{
												goto IL_003e;
											}
											if (true)
											{
												if (33 + -33 != 0)
												{
													continue;
												}
												goto IL_0053;
											}
											goto IL_00b7;
										}
									}
									goto IL_007d;
								}
							}
							goto IL_034d;
						}
						goto IL_07a6;
					}
				}
				goto IL_01ce;
			}
			goto IL_028f;
		}
		goto IL_03e9;
		IL_0053:
		if (-112 + 113 == 0)
		{
			goto IL_0257;
		}
		string text6 = _52342119.ToString();
		if (85 - 85 != 0)
		{
			goto IL_0473;
		}
		array2[4] = text6;
		if (-60 + 60 == 0)
		{
			if (-127 - -127 != 0)
			{
				goto IL_01ce;
			}
			if (81 - 80 == 0)
			{
				goto IL_07a6;
			}
			if (68 + -67 == 0)
			{
				goto IL_00b7;
			}
			array2[5] = ") \r";
			if (-124 - -124 == 0)
			{
				if (-48 + 48 != 0)
				{
					goto IL_0257;
				}
				string value = string.Concat(array2);
				if (-18 - -18 != 0)
				{
					goto IL_07a6;
				}
				textWriter.Write(value);
				if (43 + -42 == 0)
				{
					goto IL_01ce;
				}
			}
		}
		goto IL_007d;
		IL_034d:
		if (true)
		{
			goto IL_003e;
		}
		goto IL_007d;
		IL_007d:
		if (102 - 102 != 0)
		{
			goto IL_00b7;
		}
		goto IL_01ce;
		IL_00b7:
		while (true)
		{
			int num7 = _52342125;
			if (-32 - -33 == 0)
			{
				return;
			}
			if (31 - 30 == 0)
			{
				break;
			}
			int num8 = num7 & 0x10000004;
			if (-87 + 87 != 0)
			{
				goto IL_02d2;
			}
			if (124 - 124 == 0)
			{
				bool flag12 = num8 == 268435460;
				if (true)
				{
					if (122 - 122 != 0)
					{
						continue;
					}
					bool flag13 = !flag12;
					if (true)
					{
						flag3 = flag13;
						if (50 - 49 == 0)
						{
							continue;
						}
						goto IL_0304;
					}
				}
				goto IL_034d;
			}
			goto IL_03aa;
		}
		goto IL_007d;
		IL_03e9:
		while (-65 - -65 != 0)
		{
		}
		goto IL_0473;
		IL_0452:
		if (82 + -82 != 0)
		{
			goto IL_02d2;
		}
		return;
		IL_0257:
		if (-57 + 58 == 0)
		{
			goto IL_02d2;
		}
		_52342113();
		if (-104 + 105 == 0)
		{
			goto IL_034d;
		}
		goto IL_03e9;
		IL_02d2:
		if (9 + -9 != 0)
		{
			goto IL_011b;
		}
		goto IL_07a6;
		IL_01ce:
		if (-39 + 40 == 0)
		{
			goto IL_00b7;
		}
		goto IL_011b;
		IL_003e:
		TextWriter error = Console.Error;
		if (-89 + 89 == 0)
		{
			textWriter2 = error;
			if (77 - 77 == 0)
			{
				goto IL_03aa;
			}
		}
		goto IL_02d2;
		IL_0473:
		if (-116 - -116 == 0)
		{
			_52342129 = true;
			if (60 + -59 == 0)
			{
				goto IL_034d;
			}
			goto IL_0452;
		}
		goto IL_0268;
	}

	private void _52342110(object _474635370, ConsoleCancelEventArgs _474635371)
	{
		if (true)
		{
			goto IL_003d;
		}
		goto IL_004e;
		IL_004e:
		while (-112 + 113 == 0)
		{
		}
		_52342129 = true;
		if (-18 - -18 != 0)
		{
			goto IL_003d;
		}
		return;
		IL_003d:
		while (-89 + 89 == 0)
		{
			_52342113();
			if (true)
			{
				while (50 - 49 == 0)
				{
				}
				break;
			}
		}
		goto IL_004e;
	}

	private void _52342111(object _26796726, ElapsedEventArgs _26796727)
	{
		do
		{
			if (81 - 80 == 0)
			{
			}
			int num;
			do
			{
				num = _341060266._52341819();
			}
			while (50 - 49 == 0);
			_52342127 = num;
		}
		while (-18 - -18 != 0);
	}

	private void _52342112()
	{
		if (27 + -26 != 0)
		{
			System.Timers.Timer timer = _52342116;
			if (8 + -8 == 0)
			{
				timer.Stop();
				if (-89 + 90 != 0)
				{
					if (122 - 122 == 0)
					{
						System.Timers.Timer timer2 = _52342116;
						if (-102 + 102 != 0)
						{
							goto IL_0146;
						}
						if (-87 + 88 == 0)
						{
							goto IL_0055;
						}
						timer2.Enabled = false;
						if (-32 - -33 != 0)
						{
							if (-103 + 104 == 0)
							{
								goto IL_010c;
							}
							System.Timers.Timer timer3 = _52342116;
							if (39 - 39 == 0)
							{
								timer3.Dispose();
								if (true)
								{
								}
								goto IL_0055;
							}
						}
					}
					goto IL_00ec;
				}
				goto IL_0005;
			}
		}
		goto IL_0055;
		IL_00ec:
		if (-48 + 48 != 0)
		{
			goto IL_0005;
		}
		goto IL_010c;
		IL_010c:
		System.Timers.Timer timer4 = _52342117;
		if (99 + -99 == 0)
		{
			if (50 - 49 == 0)
			{
				goto IL_0005;
			}
			timer4.Enabled = false;
			if (102 - 102 != 0)
			{
				goto IL_0055;
			}
			goto IL_0146;
		}
		goto IL_0040;
		IL_0146:
		while (-87 + 87 != 0)
		{
		}
		goto IL_0040;
		IL_0055:
		while (-112 + 113 == 0)
		{
		}
		goto IL_0005;
		IL_0005:
		System.Timers.Timer timer5 = _52342117;
		if (-18 - -18 == 0)
		{
			timer5.Stop();
			if (81 - 80 == 0)
			{
				goto IL_0055;
			}
		}
		goto IL_00ec;
		IL_0040:
		System.Timers.Timer timer6;
		do
		{
			timer6 = _52342117;
		}
		while (-89 + 89 != 0);
		timer6.Dispose();
		if (85 - 85 != 0)
		{
			goto IL_0005;
		}
		if (21 - 20 == 0)
		{
			goto IL_0055;
		}
	}

	private void _52342113()
	{
		bool flag2 = default;
		if (true)
		{
			_341060317 obj = _52342115;
			if (96 - 95 != 0)
			{
				obj._52342112();
				if (77 + -76 == 0)
				{
					goto IL_00c2;
				}
				if (8 - 7 != 0)
				{
					Icon icon = _52342124;
					if (-36 - -36 == 0)
					{
						if (46 - 46 == 0)
						{
							bool flag = icon == null;
							if (-87 - -87 == 0)
							{
								flag2 = flag;
								if (-33 + 33 != 0)
								{
									goto IL_027b;
								}
								bool flag3 = flag2;
								if (true)
								{
									if (!flag3)
									{
										if (-(-1) == 0)
										{
											goto IL_027b;
										}
										_341060317 obj2 = _52342115;
										if (6 - 5 == 0)
										{
											goto IL_0074;
										}
										if (-89 + 90 == 0)
										{
											goto IL_00e9;
										}
										if (-87 + 87 == 0)
										{
											PaintEventHandler value = _52342106;
											if (122 - 122 == 0)
											{
												obj2.Paint -= value;
												if (21 - 20 == 0)
												{
													goto IL_0074;
												}
												if (27 + -26 == 0)
												{
													goto IL_01a1;
												}
											}
										}
									}
									int num = _52342125;
									if (-102 + 102 == 0)
									{
										if (39 - 39 == 0)
										{
											int num2 = num & 0x10000004;
											if (15 - 14 == 0)
											{
												goto IL_009a;
											}
											if (115 + -115 == 0)
											{
												bool flag4 = num2 == 268435460;
												if (-112 + 113 != 0)
												{
													if (-0 != 0)
													{
														goto IL_00e9;
													}
													bool flag5 = !flag4;
													if (81 - 80 == 0)
													{
														goto IL_01da;
													}
													flag2 = flag5;
													if (-18 - -18 != 0)
													{
														goto IL_009a;
													}
												}
												goto IL_00c2;
											}
										}
										goto IL_0015;
									}
								}
								goto IL_00e9;
							}
						}
						goto IL_01da;
					}
					goto IL_0074;
				}
			}
		}
		goto IL_009a;
		IL_027b:
		bool treatControlCAsInput = _52342126;
		if (65 - 65 != 0)
		{
			goto IL_0074;
		}
		Console.TreatControlCAsInput = treatControlCAsInput;
		if (-78 + 78 == 0)
		{
		}
		goto IL_01da;
		IL_00e9:
		TextWriter textWriter = default;
		do
		{
			TextWriter error = Console.Error;
			if (-48 + 48 != 0)
			{
				break;
			}
			textWriter = error;
		}
		while (126 - 125 == 0);
		goto IL_0015;
		IL_0015:
		TextWriter textWriter2;
		do
		{
			textWriter2 = textWriter;
		}
		while (50 - 49 == 0);
		string text = _52342121;
		if (-87 + 88 == 0)
		{
			goto IL_00c2;
		}
		if (true)
		{
			string text2 = _52342122;
			if (-32 - -33 != 0)
			{
				if (-89 + 89 != 0)
				{
					goto IL_00e9;
				}
				string value2 = text + ": " + text2 + "      ";
				if (99 + -99 != 0)
				{
					goto IL_01da;
				}
				textWriter2.WriteLine(value2);
				if (true)
				{
				}
			}
		}
		goto IL_009a;
		IL_01da:
		if (-48 - -49 == 0)
		{
			goto IL_0074;
		}
		goto IL_01a1;
		IL_00c2:
		bool flag6 = flag2;
		if (85 - 85 == 0)
		{
			if (flag6)
			{
				return;
			}
			if (8 + -8 != 0)
			{
				goto IL_01a1;
			}
		}
		goto IL_0074;
		IL_01a1:
		if (-105 - -105 != 0)
		{
			goto IL_0074;
		}
		return;
		IL_0074:
		if (102 - 102 != 0)
		{
			goto IL_009a;
		}
		goto IL_00e9;
		IL_009a:
		if (-103 + 104 == 0)
		{
			goto IL_0015;
		}
		goto IL_027b;
	}

	private void _52342114(object _82042260, EventArgs _82042261)
	{
		if (-105 - -105 == 0)
		{
			bool flag = _52342129;
			if (27 + -26 != 0)
			{
				if (-89 + 90 == 0)
				{
					goto IL_014e;
				}
				bool flag2 = !flag;
				if (-102 + 102 == 0)
				{
					bool flag3 = flag2;
					if (-87 + 87 == 0)
					{
						bool flag4 = flag3;
						if (-87 + 88 == 0)
						{
							goto IL_001a;
						}
						if (flag4)
						{
							return;
						}
						if (-48 + 48 != 0)
						{
							goto IL_0041;
						}
						if (-103 + 104 == 0)
						{
							goto IL_014e;
						}
						System.Windows.Forms.Timer timer = _52342118;
						if (39 - 39 == 0)
						{
							timer.Stop();
							if (15 - 14 == 0)
							{
								goto IL_001a;
							}
							if (-112 + 113 == 0)
							{
								goto IL_00bf;
							}
						}
					}
				}
			}
			goto IL_0005;
		}
		goto IL_0041;
		IL_014e:
		while (8 + -8 != 0)
		{
		}
		goto IL_001a;
		IL_001a:
		System.Windows.Forms.Timer timer2 = _52342118;
		if (50 - 49 == 0)
		{
			goto IL_0005;
		}
		timer2.Dispose();
		if (102 - 102 == 0)
		{
			goto IL_00bf;
		}
		goto IL_014e;
		IL_0005:
		while (true)
		{
			System.Windows.Forms.Timer timer3 = _52342118;
			if (-18 - -18 != 0)
			{
				continue;
			}
			if (true)
			{
				timer3.Enabled = false;
				if (99 + -99 == 0)
				{
					break;
				}
			}
		}
		goto IL_014e;
		IL_00bf:
		if (85 - 85 == 0)
		{
			goto IL_0041;
		}
		goto IL_011c;
		IL_011c:
		if (122 - 122 == 0)
		{
			if (-32 - -33 == 0)
			{
				goto IL_0005;
			}
			return;
		}
		goto IL_014e;
		IL_0041:
		while (-89 + 89 == 0)
		{
			Dispose();
			if (21 - 20 == 0)
			{
				continue;
			}
			goto IL_011c;
		}
		goto IL_001a;
	}

	static _341060317()
	{
		if (true)
		{
			_52342127 = 7;
			if (-89 + 89 == 0)
			{
			}
		}
		while (true)
		{
			if (81 - 80 == 0)
			{
				continue;
			}
			_52342128 = false;
			if (50 - 49 == 0)
			{
			}
			if (true)
			{
				_52342129 = false;
				if (-18 - -18 == 0)
				{
					break;
				}
			}
		}
	}
}
