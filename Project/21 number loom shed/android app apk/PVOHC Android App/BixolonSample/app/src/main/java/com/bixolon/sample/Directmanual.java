package com.bixolon.sample;

import android.app.AlertDialog;
import android.app.ProgressDialog;
import android.content.Context;
import android.content.DialogInterface;
import android.content.Intent;
import android.net.wifi.WifiInfo;
import android.net.wifi.WifiManager;
import android.os.AsyncTask;
import android.os.Bundle;
import android.support.v7.app.AppCompatActivity;
import android.view.MotionEvent;
import android.view.View;
import android.widget.AdapterView;
import android.widget.ArrayAdapter;
import android.widget.Button;
import android.widget.Spinner;
import android.widget.TextView;
import android.widget.Toast;

import java.io.DataOutputStream;
import java.io.PrintWriter;
import java.net.Socket;
import java.sql.Connection;
import java.sql.ResultSet;
import java.sql.Statement;

public class Directmanual extends AppCompatActivity {
    Spinner craneslct;
    public static ProgressDialog PDialog = null;
    Button btnEmg;
    Button btnDel;
    Button btn;
    Button btn1;
    Button btn2;
    Button btn3;
    Button btn5;
    Button btn6;
    String ip = "";
    TextView txt;
    TextView txt1;
    TextView txt2;
    TextView txt3;
    String crane;
    Connection con;
    ConnectionClass connectionClass;
    String ulpoint;
    DbManager db;


    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.activity_directmanual);
        craneslct = (Spinner) findViewById(R.id.spinner);

        btn = (Button) findViewById(R.id.button4);
        btn1 = (Button) findViewById(R.id.button5);
        btn2 = (Button) findViewById(R.id.button6);
        btn3 = (Button) findViewById(R.id.button7);

        txt = (TextView) findViewById(R.id.textView3);
        txt1 = (TextView) findViewById(R.id.textView12);
        txt2 = (TextView) findViewById(R.id.textView11);
        txt3 = (TextView) findViewById(R.id.textView13);

        connectionClass = new ConnectionClass();
        db = new DbManager(this);

        btnEmg = (Button) findViewById(R.id.btnEmg);
        btnDel = (Button) findViewById(R.id.btnDel);

        btnEmg.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                try {
                    Emergency emergency = new Emergency();
                    emergency.execute("");
                } catch (Exception er) {
                }
            }
        });

        ArrayAdapter<String> myAdapter = new ArrayAdapter<String>(Directmanual.this, android.R.layout.simple_list_item_1, getResources().getStringArray(R.array.craneselect));
        myAdapter.setDropDownViewResource(android.R.layout.simple_spinner_dropdown_item);
        craneslct.setAdapter(myAdapter);

        btnDel.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                try {

                    AlertDialog.Builder builder = new AlertDialog.Builder( Directmanual.this);
                    builder.setTitle(R.string.app_name);
                    builder.setMessage("Do you want to send Delete command ?");
                    builder.setPositiveButton("Yes", new DialogInterface.OnClickListener() {
                        public void onClick(DialogInterface dialog, int id) {
                            dialog.dismiss();
                            Connection con = connectionClass.CONN("PeeveeOHCPosSystem1");
                            crane = craneslct.getSelectedItem().toString();
                            if (con != null) {
//                        String query4 = "delete from OHRequest_Queue_Data where OHCrane='"+crane+"'";
//                        Statement stmt = con.createStatement();
//                        stmt.executeUpdate(query4);

                                String query4 = "Update OH_ManualOper_Status set manualSt='0' where OHC='" + crane + "'";
                                String query = "update OHStatus_Data set statuscode='I' where OHCrane='" + crane + "'";
                                String del = "delete from OHRequest_Queue_Data where OHCrane='" + crane + "'";

                                try {
                                    Statement stmt = con.createStatement();
                                    stmt.executeUpdate(query4);

                                    Statement st1 = con.createStatement();
                                    st1.executeUpdate(query);

                                    Statement stdel = con.createStatement();
                                    stdel.executeUpdate(del);
                                    con.close();
                                } catch (Exception er) {
                                    Toast.makeText(getApplicationContext(), er.toString(), Toast.LENGTH_LONG).show();
                                }
                                try {
                                    Emergency emergency = new Emergency();
                                    emergency.execute("");
                                } catch (Exception er) {
                                }
//                                try {
//                                    if (crane.equals("A")) {
//                                        try {
//                                            Socket s = new Socket("192.168.40.20", 6001);
//                                            PrintWriter pw = new PrintWriter(s.getOutputStream());
//                                            pw.write("E");
//                                            pw.flush();
//                                            pw.close();
//                                            s.close();
//                                        } catch (Exception ee) {
//                                            System.out.println(ee.toString());
//                                        }
//                                    } else if (crane.equals("B")) {
//                                        try {
//                                            Socket s = new Socket("192.168.40.20", 7001);
//                                            PrintWriter pw = new PrintWriter(s.getOutputStream());
//                                            pw.write("E");
//                                            pw.flush();
//                                            pw.close();
//                                            s.close();
//                                        } catch (Exception ee) {
//                                            System.out.println(ee.toString());
//                                        }
//                                    } else if (crane.equals("C")) {
//                                        try {
//                                            Socket s = new Socket("192.168.40.20", 5001);
//                                            PrintWriter pw = new PrintWriter(s.getOutputStream());
//                                            pw.write("E");
//                                            pw.flush();
//                                            pw.close();
//                                            s.close();
//                                        } catch (Exception ee) {
//                                            System.out.println(ee.toString());
//                                        }
//                                    }
//                                } catch (Exception ee) {
//                                }

                            }
                        }
                    });
                    builder.setNegativeButton("No", new DialogInterface.OnClickListener() {
                        public void onClick(DialogInterface dialog, int id) {
                            dialog.dismiss();
                        }
                    });
                    AlertDialog alert = builder.create();
                    alert.show();
                } catch (Exception ex) {

                }
            }
        });



        try {
            WifiManager wifiMan = (WifiManager) getApplicationContext().getSystemService(Context.WIFI_SERVICE);
            WifiInfo wifiInf = wifiMan.getConnectionInfo();
            int ipAddress = wifiInf.getIpAddress();
            ip = String.format("%d.%d.%d.%d", (ipAddress & 0xff), (ipAddress >> 8 & 0xff), (ipAddress >> 16 & 0xff), (ipAddress >> 24 & 0xff));
        } catch (Exception ert) {
            ip = "192.168.40.51";
        }

        craneslct.setOnItemSelectedListener(new AdapterView.OnItemSelectedListener() {
            @Override
            public void onItemSelected(AdapterView<?> parent, View view, int position, long id) {
                crane = craneslct.getSelectedItem().toString();
                ulpoint = "";
                con = null;
                //Logic to get the station ID from SQL server database
                try {
                    con = connectionClass.CONN("PeeveeOHCPosSystem1");
                    if (con != null) {
                        String query4 = "Select Status from Man_Service_status where Crane='" + crane + "'";
                        Statement stmt = con.createStatement();
                        ResultSet rt = stmt.executeQuery(query4);

                        if (rt.next()) {
                            ulpoint = rt.getString(1);

                            Toast.makeText(getApplicationContext(), "Status=" + ulpoint, Toast.LENGTH_LONG).show();
                            if (ulpoint.contains("1")) {
                                btn.setVisibility(View.VISIBLE);
                                btn1.setVisibility(View.VISIBLE);
                                btn2.setVisibility(View.VISIBLE);
                                btn3.setVisibility(View.VISIBLE);

                            } else {
                                btn.setVisibility(View.INVISIBLE);
                                btn1.setVisibility(View.INVISIBLE);
                                btn2.setVisibility(View.INVISIBLE);
                                btn3.setVisibility(View.INVISIBLE);

                                Toast.makeText(getApplicationContext(), "Server Service Is Closed For Crane:" + crane + ". Please Run The Service First!", Toast.LENGTH_LONG).show();
                            }
                        } else {
                            stmt.close();
                            rt.close();
                            con.close();
                            //Toast.makeText(getApplicationContext(),"Fail To Read Server Service status!",Toast.LENGTH_LONG).show();return;
                        }
                        stmt.close();
                        rt.close();
                        con.close();

                    }

                } catch (Exception ee) {

//                                btn.setVisibility(View.INVISIBLE);
//                                btn1.setVisibility(View.INVISIBLE);
//                                btn2.setVisibility(View.INVISIBLE);
//                                btn3.setVisibility(View.INVISIBLE);
                    Toast.makeText(getApplicationContext(), ee.toString() + " while reading the Server Service status", Toast.LENGTH_LONG).show();
                    return;
                }
            }

            @Override
            public void onNothingSelected(AdapterView<?> parent) {

            }
        });

        btn.setOnTouchListener(new View.OnTouchListener() {


            @Override
            public boolean onTouch(View view, MotionEvent motionEvent) {
                if (motionEvent.getAction() == MotionEvent.ACTION_DOWN) {
                    txt.setText("UP");
                    txt2.setText("");
                    txt3.setText("");
                    txt1.setText("");
                    crane = craneslct.getSelectedItem().toString();

                    if (crane.equals("A")) {
                        MessageSender11 messageSender11 = new MessageSender11();
                        messageSender11.execute("U:" + ip);//6700
                    } else if (crane.equals("B")) {
                        MessageSender1 messageSender = new MessageSender1();
                        messageSender.execute("U:" + ip);//7700
                    } else if (crane.equals("C")) {
                        MessageSender13 messageSender13 = new MessageSender13();
                        messageSender13.execute("U:" + ip);
                    }
                } else if (motionEvent.getAction() == MotionEvent.ACTION_UP) {
                    txt.setText("");
                    txt2.setText("");
                    txt3.setText("");
                    txt1.setText("");
                    crane = craneslct.getSelectedItem().toString();

                    if (crane.equals("A")) {
                        MessageSender11 messageSender11 = new MessageSender11();
                        messageSender11.execute("B:" + ip);
                    } else if (crane.equals("B")) {
                        MessageSender1 messageSender = new MessageSender1();
                        messageSender.execute("B:" + ip);
                    } else if (crane.equals("C")) {
                        MessageSender13 messageSender13 = new MessageSender13();
                        messageSender13.execute("B:" + ip);
                    }
                }
                return true;
            }

        });

        btn1.setOnTouchListener(new View.OnTouchListener() {


            @Override
            public boolean onTouch(View view, MotionEvent motionEvent) {


                if (motionEvent.getAction() == MotionEvent.ACTION_DOWN) {
                    txt2.setText("RIGHT");
                    txt.setText("");
                    txt3.setText("");
                    txt1.setText("");
                    crane = craneslct.getSelectedItem().toString();

                    if (crane.equals("A")) {
                        MessageSender11 messageSender11 = new MessageSender11();
                        messageSender11.execute("R:" + ip);
                    } else if (crane.equals("B")) {
                        MessageSender1 messageSender = new MessageSender1();
                        messageSender.execute("R:" + ip);
                    } else if (crane.equals("C")) {
                        MessageSender13 messageSender13 = new MessageSender13();
                        messageSender13.execute("R:" + ip);
                    }

                } else if (motionEvent.getAction() == MotionEvent.ACTION_UP) {
                    txt2.setText("");
                    txt.setText("");
                    txt3.setText("");
                    txt1.setText("");
                    if (crane.equals("A")) {
                        MessageSender11 messageSender11 = new MessageSender11();
                        messageSender11.execute("B:" + ip);
                    } else if (crane.equals("B")) {
                        MessageSender1 messageSender = new MessageSender1();
                        messageSender.execute("B:" + ip);
                    } else if (crane.equals("C")) {
                        MessageSender13 messageSender13 = new MessageSender13();
                        messageSender13.execute("B:" + ip);
                    }
                }
                return true;
            }

        });

        btn2.setOnTouchListener(new View.OnTouchListener() {


            @Override
            public boolean onTouch(View view, MotionEvent motionEvent) {


                if (motionEvent.getAction() == MotionEvent.ACTION_DOWN) {
                    txt3.setText("DOWN");
                    txt1.setText("");
                    txt.setText("");
                    txt2.setText("");
                    crane = craneslct.getSelectedItem().toString();

                    if (crane.equals("A")) {
                        MessageSender11 messageSender11 = new MessageSender11();
                        messageSender11.execute("D:" + ip);
                    } else if (crane.equals("B")) {
                        MessageSender1 messageSender = new MessageSender1();
                        messageSender.execute("D:" + ip);
                    } else if (crane.equals("C")) {
                        MessageSender13 messageSender13 = new MessageSender13();
                        messageSender13.execute("D:" + ip);
                    }
                } else if (motionEvent.getAction() == MotionEvent.ACTION_UP) {
                    txt3.setText("");
                    txt1.setText("");
                    txt.setText("");
                    txt2.setText("");
                    if (crane.equals("A")) {
                        MessageSender11 messageSender11 = new MessageSender11();
                        messageSender11.execute("B:" + ip);
                    } else if (crane.equals("B")) {
                        MessageSender1 messageSender = new MessageSender1();
                        messageSender.execute("B:" + ip);
                    } else if (crane.equals("C")) {
                        MessageSender13 messageSender13 = new MessageSender13();
                        messageSender13.execute("B:" + ip);
                    }

                }
                return true;
            }

        });

        btn3.setOnTouchListener(new View.OnTouchListener() {


            @Override
            public boolean onTouch(View view, MotionEvent motionEvent) {


                if (motionEvent.getAction() == MotionEvent.ACTION_DOWN) {
                    txt1.setText("LEFT");
                    txt2.setText("");
                    txt.setText("");
                    txt3.setText("");
                    crane = craneslct.getSelectedItem().toString();

                    if (crane.equals("A")) {
                        MessageSender11 messageSender11 = new MessageSender11();
                        messageSender11.execute("L:" + ip);
                    } else if (crane.equals("B")) {
                        MessageSender1 messageSender = new MessageSender1();
                        messageSender.execute("L:" + ip);
                    } else if (crane.equals("C")) {
                        MessageSender13 messageSender13 = new MessageSender13();
                        messageSender13.execute("L:" + ip);
                    }

                } else if (motionEvent.getAction() == MotionEvent.ACTION_UP) {
                    txt1.setText("");
                    txt2.setText("");
                    txt.setText("");
                    txt3.setText("");
                    if (crane.equals("A")) {
                        MessageSender11 messageSender11 = new MessageSender11();
                        messageSender11.execute("B:" + ip);
                    } else if (crane.equals("B")) {
                        MessageSender1 messageSender = new MessageSender1();
                        messageSender.execute("B:" + ip);
                    } else if (crane.equals("C")) {
                        MessageSender13 messageSender13 = new MessageSender13();
                        messageSender13.execute("B:" + ip);
                    }
                }
                return true;
            }

        });
    }

    public class Emergency extends AsyncTask<String, String, String> {
        @Override
        protected String doInBackground(String... voids) {
            try {
                if (crane.equals("A")) {
                    try {
                        Socket s = new Socket("192.168.40.20", 6001);
                        PrintWriter pw = new PrintWriter(s.getOutputStream());
                        pw.write("E");
                        pw.flush();
                        pw.close();
                        s.close();
                    } catch (Exception ee) {
                        System.out.println(ee.toString());
                    }
                } else if (crane.equals("B")) {
                    try {
                        Socket s = new Socket("192.168.40.20", 7001);
                        PrintWriter pw = new PrintWriter(s.getOutputStream());
                        pw.write("E");
                        pw.flush();
                        pw.close();
                        s.close();
                    } catch (Exception ee) {
                        System.out.println(ee.toString());
                    }
                } else if (crane.equals("C")) {
                    try {
                        Socket s = new Socket("192.168.40.20", 5001);
                        PrintWriter pw = new PrintWriter(s.getOutputStream());
                        pw.write("E");
                        pw.flush();
                        pw.close();
                        s.close();
                    } catch (Exception ee) {
                        System.out.println(ee.toString());
                    }
                }
            } catch (Exception ee) {
            }
            return null;
        }
    }

    public class MessageSender1 extends AsyncTask<String, String, String> {
        Socket s;
        DataOutputStream dos;
        PrintWriter pw;
        String cmd = "";
        boolean isSuccess = false;

        @Override
        protected String doInBackground(String... voids) {
            try {
                cmd = voids[0];
                System.out.println("Command" + cmd + "-------------------------------------");
                s = new Socket("192.168.40.20", 7700);
                pw = new PrintWriter(s.getOutputStream());
                pw.write(cmd);
                pw.flush();
                pw.close();
                s.close();
            } catch (Exception ee) {
                System.out.println(ee.toString());
                isSuccess = false;
            }
            return null;
        }

    }


    public class MessageSender11 extends AsyncTask<String, String, String> {
        Socket s;
        DataOutputStream dos;
        PrintWriter pw;
        String cmd = "";
        boolean isSuccess = false;

        @Override
        protected String doInBackground(String... voids) {
            try {
                cmd = voids[0];
                System.out.println("Command" + cmd + "-------------------------------------");
                s = new Socket("192.168.40.20", 6700);
                pw = new PrintWriter(s.getOutputStream());
                pw.write(cmd);
                pw.flush();
                pw.close();
                s.close();
                isSuccess = true;
            } catch (Exception ee) {
                System.out.println(ee.toString());
                isSuccess = false;
            }
            return null;
        }
    }

    public class MessageSender13 extends AsyncTask<String, String, String> {
        Socket s;
        DataOutputStream dos;
        PrintWriter pw;
        String cmd = "";
        boolean isSuccess = false;

        @Override
        protected String doInBackground(String... voids) {
            try {
                cmd = voids[0];
                System.out.println("Command" + cmd + "-------------------------------------");
                s = new Socket("192.168.40.20", 5700);
                pw = new PrintWriter(s.getOutputStream());
                pw.write(cmd);
                pw.flush();
                pw.close();
                s.close();
                isSuccess = true;
            } catch (Exception ee) {
                System.out.println(ee.toString());
                isSuccess = false;
            }
            return null;
        }
    }

}