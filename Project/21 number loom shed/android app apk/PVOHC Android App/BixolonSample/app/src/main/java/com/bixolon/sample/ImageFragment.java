package com.bixolon.sample;

import android.os.Bundle;
import android.os.Handler;
import android.os.Message;
import android.support.v4.app.Fragment;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.Button;
import android.widget.EditText;
import android.widget.Toast;

import com.bixolon.sample.PrinterControl.BixolonPrinter;

import java.sql.Connection;
import java.sql.ResultSet;
import java.sql.Statement;

public class ImageFragment extends Fragment {
    Button reprint,clear;
    EditText scanRoll;
    ConnectionClass connectionClass;
    Connection con;
    private int spinnerSize = 0;

    public static ImageFragment newInstance() {
        ImageFragment fragment = new ImageFragment();
        Bundle args = new Bundle();
        fragment.setArguments(args);
        return fragment;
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

    @Override
    public void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
    }

    @Override
    public View onCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState) {
        View view = inflater.inflate(R.layout.fragment_image, container, false);
        reprint=view.findViewById(R.id.btnReprint);
        clear=view.findViewById(R.id.btnclr);
        scanRoll=view.findViewById(R.id.rollnumber);
        connectionClass=new ConnectionClass();

        reprint.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View view) {
                try {
                    if (MainActivity.getPrinterInstance() == null || !MainActivity.getPrinterInstance().isPrinterConnected()) {
                        Toast.makeText(getContext(), "Printer not connected!", Toast.LENGTH_LONG).show();
                        return;
                    }
                    if(scanRoll.getText().toString().trim().equals(""))
                    {
                        Toast.makeText(getContext(),"Enter/Scan Roll Barcode!",Toast.LENGTH_LONG).show();
                        return;
                    }
                    con = connectionClass.CONN("PeeVeeTex");
                    if (con == null) {
                        Toast.makeText(getContext(), "Database not connected!", Toast.LENGTH_LONG).show();
                        return;
                    }
                    String query4 = "select loomno,setno,sortno,mtrs,doffdt from LoomRollBarcodeGeneration where mrollno='"+scanRoll.getText().toString().trim()+"'";
                    Statement stmt = con.createStatement();
                    ResultSet rs=stmt.executeQuery(query4);
                    if(rs.next())
                    {
                        Print_LOOM_Barcode(scanRoll.getText().toString().trim(),rs.getString(1).toString().trim(),rs.getString(2).toString().trim(),rs.getString(3),rs.getString(4).toString().trim(),rs.getString(5).toString().trim());
                    }
                    else
                    {
                        Toast.makeText(getContext(),"No data present for scanned Roll Number!",Toast.LENGTH_LONG).show();
                    }
                }
                catch (Exception ee){
                    Toast.makeText(getContext(), "Error: " + ee.getMessage(), Toast.LENGTH_LONG).show();
                }
            }
        });

        clear.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View view) {
                scanRoll.setText("");
            }
        });

        return view;
    }

    public void Print_LOOM_Barcode(String rollno,String loom,String set,String sort,String meter,String doffDt)
    {
        String strData1 = "PEE VEE TEXTILES LTD,JAM\n";
        String strData11="ISO 9001:2008 UNIT\n";
        String strData2 = "Loom:       "+loom.toString();//loom
        String strData3 = "Set No.:    "+set.toString();//set
        String strData4 = "Sort No.:   "+sort.toString();//sort
        String strData5 = "Meters:     "+meter;//meter
        String strData6 = "Doff Dt.:   "+doffDt.toString();//doff dt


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
}
