package com.bixolon.sample;

import android.content.Intent;
import android.os.AsyncTask;
import android.os.Bundle;
import android.os.Handler;
import android.os.Message;
import android.view.LayoutInflater;
import android.view.View;
import android.view.View.OnClickListener;
import android.view.ViewGroup;
import android.support.v4.app.Fragment;
import android.widget.Button;
import android.widget.EditText;
import android.widget.TextView;
import android.widget.Toast;

import com.bixolon.sample.PrinterControl.BixolonPrinter;

import java.sql.Connection;
import java.sql.ResultSet;
import java.sql.Statement;
import java.text.SimpleDateFormat;
import java.util.Calendar;

public class TextFragment extends Fragment{

    private EditText textData2, textData3, textData4, textData5, num;
    private EditText editTextBarcodeData = null;
    private TextView textData6;
    ConnectionClass connectionClass;
    private Button genBarcode;

    private int spinnerAlignment = 0;
    private int spinnerFont = 0;
    private int spinnerSize = 0;

    public static TextFragment newInstance() {
        TextFragment fragment = new TextFragment();
        Bundle args = new Bundle();
        fragment.setArguments(args);
        return fragment;
    }

    @Override
    public void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
    }



    @Override
    public View onCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState) {
        View view = inflater.inflate(R.layout.fragment_text, container, false);
        Calendar calendar = Calendar.getInstance();
        SimpleDateFormat currentDate1 = new SimpleDateFormat("dd/MM/yyyy");
        String currentDate = currentDate1.format(calendar.getTime());
        genBarcode=view.findViewById(R.id.buttonPrintText);
        TextView textViewDate = (TextView) view.findViewById(R.id.dffdt);
        textViewDate.setText(currentDate);

        textData2 = view.findViewById(R.id.loom);
        textData3 = view.findViewById(R.id.sort);
        textData4 = view.findViewById(R.id.set);
        textData5 = view.findViewById(R.id.meter);
        textData6 = view.findViewById(R.id.dffdt);

        connectionClass = new ConnectionClass();

        genBarcode.setOnClickListener(new OnClickListener() {
            @Override
            public void onClick(View view) {
                DoLogin  doLogin = new DoLogin();
                doLogin.execute("");
            }
        });

        return view;
    }

    public void Print_LOOM_Barcode(String rollno,String loom,String setno,String sortno,String mtrs)
    {
        System.out.println("here");
        String strData1 = "PEE VEE TEXTILES LTD,JAM\n";
        String strData11="ISO 9001:2008 UNIT\n";
        String strData2 = "Loom:       "+loom.toString();//loom
        String strData3 = "Set No.:    "+setno.toString();//set
        String strData4 = "Sort No.:   "+sortno.toString();//sort
        String strData5 = "Meters:     "+mtrs.toString();//meter
        String strData6 = "Doff Dt.:   "+textData6.getText().toString();//doff dt


        int alignment, attribute = 0;
        alignment = MainActivity.getPrinterInstance().ALIGNMENT_CENTER;
        attribute = MainActivity.getPrinterInstance().ATTRIBUTE_FONT_B;
        MainActivity.getPrinterInstance().printText(strData1, BixolonPrinter.ALIGNMENT_CENTER, attribute, (spinnerSize + 2));
        alignment = MainActivity.getPrinterInstance().ALIGNMENT_LEFT;
        attribute = MainActivity.getPrinterInstance().ATTRIBUTE_FONT_B;
        MainActivity.getPrinterInstance().printText(strData11, BixolonPrinter.ALIGNMENT_CENTER, attribute, (spinnerSize + 1));
        MainActivity.getPrinterInstance().printText(strData2, alignment, attribute, (spinnerSize + 2));
        MainActivity.getPrinterInstance().printText("\n\n", alignment, attribute, (spinnerSize + 2));
        MainActivity.getPrinterInstance().printText(strData3, alignment, attribute, (spinnerSize + 2));
        MainActivity.getPrinterInstance().printText("\n\n", alignment, attribute, (spinnerSize + 2));
        MainActivity.getPrinterInstance().printText(strData4, alignment, attribute, (spinnerSize + 2));
        MainActivity.getPrinterInstance().printText("\n\n", alignment, attribute, (spinnerSize + 2));
        MainActivity.getPrinterInstance().printText(strData5, alignment, attribute, (spinnerSize + 2));
        MainActivity.getPrinterInstance().printText("\n\n", alignment, attribute, (spinnerSize + 2));
        MainActivity.getPrinterInstance().printText(strData6, alignment, attribute, (spinnerSize + 2));
        MainActivity.getPrinterInstance().printText("\n\n", alignment, attribute, (spinnerSize + 2));

        String data = rollno.toString();//barcode
        int width = 2;
        int height = 100;
        int symbology = 0, Hri = 0;
        symbology = MainActivity.getPrinterInstance().BARCODE_TYPE_Code128;
        alignment = MainActivity.getPrinterInstance().ALIGNMENT_CENTER;
        Hri = MainActivity.getPrinterInstance().BARCODE_HRI_BELOW;
        MainActivity.getPrinterInstance().printBarcode(data, symbology, width, height, alignment, Hri);
        MainActivity.getPrinterInstance().printText("\n\n", alignment, attribute, (spinnerSize + 1));
        }

    public class DoLogin extends AsyncTask<String,String,String>
    {
        String z = "";
        Boolean isSuccess = false;

        String loomno = textData2.getText().toString();
        String setno = textData4.getText().toString();
        String sortnoo = textData3.getText().toString();
        String mtrs = textData5.getText().toString();
        String doffdt = textData6.getText().toString();
        String rollnoo;
        String part,part2;
        int intpart1;

        String yr;
        @Override
        protected void onPreExecute() {

        }

        @Override
        protected void onPostExecute(String r) {
            Toast.makeText(getContext(),r,Toast.LENGTH_LONG).show();

            if(isSuccess) {
                textData2.setText("");
                textData4.setText("");
                textData3.setText("");
                textData5.setText("");
            }

        }

        @Override
        protected String doInBackground(String... params) {



            if(loomno.trim().equals("")|| setno.trim().equals("")||sortnoo.trim().equals("")||mtrs.trim().equals(""))
                z = "Please fill all the fields";
            else if (MainActivity.getPrinterInstance() == null || !MainActivity.getPrinterInstance().isPrinterConnected())
                z = "Printer not connected!";
            else
            {
                try {
                    Connection con = connectionClass.CONN("PeeVeeTex");

                    if (con == null) {
                        z = "Database not connected!";
                    } else {
                        Connection con1 = con;
                        Connection con2 = con;

                        String query1 = "Select Warp_count,Weft_count,EPI,PPI from Article where Sort_no='"+sortnoo.toUpperCase()+"'";
                        Statement stmt1 = con.createStatement();
                        ResultSet rs =stmt1.executeQuery(query1);

                        String Warp_count, Weft_count,epi,ppi;



                        if(rs.next()){

                            Calendar calendar1 = Calendar.getInstance();
                            SimpleDateFormat format3 = new SimpleDateFormat("HH:mm:ss");
                            String time = "" + format3.format(calendar1.getTime());

                            yr= doffdt.substring(8).toString();

                            Warp_count = rs.getString(1);
                            Weft_count = rs.getString(2);
                            epi = rs.getString(3);
                            ppi =rs.getString(4);

                            String query2 = "Select rollno from LoomRollno";
                            Statement stmt2 = con1.createStatement();

                            ResultSet rs1 = stmt2.executeQuery(query2);

                            if(rs1.next())
                            {

                              try {
                                    rollnoo = rs1.getString(1); //M26L288584
                                    part = rollnoo.substring(4); // 288584
                                    part2=rollnoo.substring(0,4); // M26L
                                    intpart1 = Integer.parseInt(part); // 1
                                    intpart1++; // 2
                                }
                                catch (Exception ee)
                                {
                                    z="INVALID";
                                }
                                String PT2=String.valueOf(intpart1);

                                if(PT2.length()==1)
                                {
                                    PT2="00000"+PT2;
                                }
                                else if(PT2.length()==2)
                                {
                                    PT2="0000"+PT2;
                                }
                                else if(PT2.length()==3)
                                {
                                    PT2="000"+PT2;
                                }
                                else if(PT2.length()==4)
                                {
                                    PT2="00"+PT2;
                                }
                                else if(PT2.length()==5)
                                {
                                    PT2="0"+PT2;
                                }

                                String finalRollNo=part2+PT2;
                                String query = "Insert into LoomRollBarcodeGeneration (mrollno,loomno,setno,sortno,mtrs,warpcount,weftcount,epi,ppi,doffdt,edate,GYear,RollNo,etime) VALUES('"+ finalRollNo +"','"+loomno+"','"+setno.toUpperCase()+"','"+sortnoo.toUpperCase()+"',"+mtrs+",'"+Warp_count.toUpperCase()+"','"+Weft_count.toUpperCase()+"','"+epi+"','"+ppi+"','"+doffdt+"','"+doffdt+"','"+yr+"',"+ intpart1 +",'"+time+"')";
                                Statement stmt = con2.createStatement();
                                //z=query;
                                stmt.executeUpdate(query);
                                //Toast.makeText(getApplicationContext(),"Inserted",Toast.LENGTH_LONG);
                                z="inserted";
                                Print_LOOM_Barcode(finalRollNo,loomno,setno.toUpperCase(),sortnoo.toUpperCase(),mtrs);


                                isSuccess = true;
                                z="Barcode Generated Succesfully!!!";

                            }
                            else
                            {
                                z="Max roll no. not present in DB";
                            }
                        }
                        else
                        {
                            z="Entered Sort No. "+ sortnoo +" not present in Master DB!!!";
                        }
                    }
                }
                catch (Exception ex)
                {
                    isSuccess = false;
                    z = ex.toString();
                }
            }
            return z;
        }


    }

    public void setDeviceLog(String data) {
        mHandler.obtainMessage(0, 0, 0, data).sendToTarget();
    }

    public final Handler mHandler = new Handler(new Handler.Callback() {
        @SuppressWarnings("unchecked")
        @Override
        public boolean handleMessage(Message msg) {
            switch (msg.what) {
                case 0:
                    break;
            }
            return false;
        }
    });



}





















