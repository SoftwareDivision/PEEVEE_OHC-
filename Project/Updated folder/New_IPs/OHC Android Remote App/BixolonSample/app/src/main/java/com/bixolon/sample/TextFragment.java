package com.bixolon.sample;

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
    ServerConClass srvCon;

    private Button genBarcode;
    String loomno;
    String setno;
    String sortnoo;
    String mtrs;
    String doffdt;
    String intpart1;
    String yr;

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
        srvCon=new ServerConClass();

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
        String strData11="ISO 9001:2015 UNIT\n";
        String strData22 = "Roll No.:      "+rollno.toString();//roll number
        String strData2 = "Loom:  "+loom.toString()+"     Set no.: "+setno.toString().toUpperCase();//loom
        String strData3 = "Sort No.:       "+sortno.toString();//set
//        String strData4 = "Set No.:    "+setno.toString();//sort
        String strData5 = "Meters:         "+mtrs.toString();//meter
        String strData6 = "Doff Dt.:       "+textData6.getText().toString();//doff dt


        int alignment, attribute = 0;
        alignment = MainActivity.getPrinterInstance().ALIGNMENT_CENTER;
        attribute = MainActivity.getPrinterInstance().ATTRIBUTE_FONT_B;
        MainActivity.getPrinterInstance().printText(strData1, BixolonPrinter.ALIGNMENT_CENTER, attribute, (spinnerSize + 2));
        alignment = MainActivity.getPrinterInstance().ALIGNMENT_LEFT;
        attribute = MainActivity.getPrinterInstance().ATTRIBUTE_FONT_B;
        MainActivity.getPrinterInstance().printText(strData11, BixolonPrinter.ALIGNMENT_CENTER, attribute, (spinnerSize + 1));
        MainActivity.getPrinterInstance().printText(strData22, alignment, attribute, (spinnerSize + 2));
        MainActivity.getPrinterInstance().printText("\n\n", alignment, attribute, (spinnerSize + 2));
        MainActivity.getPrinterInstance().printText(strData2, alignment, attribute, (spinnerSize + 2));
        MainActivity.getPrinterInstance().printText("\n\n", alignment, attribute, (spinnerSize + 2));
        MainActivity.getPrinterInstance().printText(strData3, alignment, attribute, (spinnerSize + 2));
        MainActivity.getPrinterInstance().printText("\n\n", alignment, attribute, (spinnerSize + 2));
        //MainActivity.getPrinterInstance().printText(strData4, alignment, attribute, (spinnerSize + 2));
        //MainActivity.getPrinterInstance().printText("\n\n", alignment, attribute, (spinnerSize + 2));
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
        String qer="";
        @Override
        protected void onPreExecute() {
            loomno = textData2.getText().toString();
            setno = textData4.getText().toString();
            sortnoo = textData3.getText().toString();
            mtrs = textData5.getText().toString();
            doffdt = textData6.getText().toString();
            isSuccess=false;
        }

        @Override
        protected void onPostExecute(String r) {
            Toast.makeText(getContext(),r,Toast.LENGTH_SHORT).show();

            if(isSuccess) {
                try {
                    textData2.setText("");
                    textData4.setText("");
                    textData3.setText("");
                    textData5.setText("");
                }
                catch (Exception ee){}
                Toast.makeText(getContext(),r,Toast.LENGTH_SHORT).show();
            }

        }

        @Override
        protected String doInBackground(String... params) {



            if(loomno.trim().equals("")|| setno.trim().equals("")||sortnoo.trim().equals("")||mtrs.trim().equals(""))
                z = "Please fill all the fields";
            else
            {
                try {
                    Connection con = connectionClass.CONN("PeeVeeTex");
                    Connection con1 = connectionClass.CONN("PeeVeeTex");
                    Connection con2 = connectionClass.CONN("PeeVeeTex");
                    Connection consrv = srvCon.CONN("PeeVeeTex");

                    if (con == null) {
                        z = "not connected";
                    } else {

                        String query1 = "Select Warp_count,Weft_count,EPI,PPI from Article where Sort_no='"+sortnoo.toUpperCase()+"'";
                        Statement stmt1 = con.createStatement();
                        ResultSet rs =stmt1.executeQuery(query1);

                        String Warp_count, Weft_count;
                        int epi,ppi;

                        if(rs.next()){

                            Calendar calendar1 = Calendar.getInstance();
                            SimpleDateFormat format3 = new SimpleDateFormat("HH:mm:ss");
                            String time = "" + format3.format(calendar1.getTime());

                            yr= doffdt.substring(8).toString();

                            Warp_count = rs.getString(1);
                            Weft_count = rs.getString(2);
                            epi = Integer.parseInt( rs.getString(3).toString().trim());
                            ppi = Integer.parseInt(rs.getString(4).toString().trim());
                            String mm=doffdt.substring(3,5).toString();
                            String query2 = "";
                            if(Integer.parseInt(mm)>=1 && Integer.parseInt(mm)<=3)
                            {
                                query2="select 'M'+SUBSTRING(CAST(YEAR(GETDATE()) as varchar),3,2)+''+(SELECT MonthCode from MonthMaster where Month=RIGHT('0' +RTRIM(CAST(MONTH(GETDATE()) as varchar)),2))+''+RIGHT('00000'+RTRIM(CAST(isnull(max(RollNo)+1,1) AS varchar)),6) as rollno from LoomRollBarcodeGeneration where convert(date,edate,104) between convert(date,'01/04/'+CAST(YEAR(GETDATE())-1 as varchar),104) and CONVERT(date,GETDATE(),104)";
                            }
                            else if(Integer.parseInt(mm)>=4 && Integer.parseInt(mm)<=12)
                            {
                                query2="select 'M'+SUBSTRING(CAST(YEAR(GETDATE()) as varchar),3,2)+''+(SELECT MonthCode from MonthMaster where Month=RIGHT('0' +RTRIM(CAST(MONTH(GETDATE()) as varchar)),2))+''+RIGHT('00000'+RTRIM(CAST(isnull(max(RollNo)+1,1) AS varchar)),6) as rollno from LoomRollBarcodeGeneration where convert(date,edate,104) between convert(date,'01/04/'+CAST(YEAR(GETDATE()) as varchar),104) and CONVERT(date,GETDATE(),104)";
                            }
                            Statement stmt2 = con1.createStatement();

                            ResultSet rs1 = stmt2.executeQuery(query2);

                            if(rs1.next())
                            {
                                String finalRollNo=rs1.getString(1);
                                intpart1 = finalRollNo.substring(6); // 000001

                                String query = "Insert into LoomRollBarcodeGeneration (mrollno,loomno,setno,sortno,mtrs,warpcount,weftcount,epi,ppi,doffdt,edate,GYear,RollNo,etime) VALUES('"+ finalRollNo +"','"+loomno+"','"+setno.toUpperCase()+"','"+sortnoo.toUpperCase()+"',"+mtrs+",'"+Warp_count.toUpperCase()+"','"+Weft_count.toUpperCase()+"','"+epi+"','"+ppi+"','"+doffdt+"','"+doffdt+"','"+yr+"',"+ intpart1 +",'"+time+"')";
                                Statement stmt = con2.createStatement();
                                //z=query;
                                stmt.executeUpdate(query);

                                String querys = "Insert into LoomRollBarcodeGeneration (mrollno,loomno,setno,sortno,mtrs,warpcount,weftcount,epi,ppi,doffdt,edate,GYear,RollNo,etime) VALUES('"+ finalRollNo +"','"+loomno+"','"+setno.toUpperCase()+"','"+sortnoo.toUpperCase()+"',"+mtrs+",'"+Warp_count.toUpperCase()+"','"+Weft_count.toUpperCase()+"','"+epi+"','"+ppi+"','"+doffdt+"','"+doffdt+"','"+yr+"',"+ intpart1 +",'"+time+"')";
                                Statement stmts = consrv.createStatement();
                                //z=query;
                                stmts.executeUpdate(querys);

                                z="inserted";
                                Print_LOOM_Barcode(finalRollNo,loomno,setno.toUpperCase(),sortnoo.toUpperCase(),mtrs);
                                z="Barcode Generated Succesfully!!!";
                                isSuccess=true;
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
                    z = ex.toString()+" ::::::::"+qer;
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





















