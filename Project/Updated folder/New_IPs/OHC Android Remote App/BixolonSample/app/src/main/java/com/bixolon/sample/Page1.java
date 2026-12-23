package com.bixolon.sample;

import android.content.Intent;
import android.os.Bundle;
import android.support.v7.app.AppCompatActivity;
import android.view.View;

public class Page1 extends AppCompatActivity {

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.activity_page1);
    }

    public void rollgenerationenter(View view) {
        Intent intent = new Intent(Page1.this, MainActivity.class);
        startActivity(intent);
    }

    public void rolldoffingenter(View view) {
        Intent intent = new Intent(Page1.this, afterRollDoffing.class);
        startActivity(intent);
    }

    public void manualenter(View view) {
        Intent intent = new Intent(Page1.this, Directmanual.class);
        startActivity(intent);
    }
}
