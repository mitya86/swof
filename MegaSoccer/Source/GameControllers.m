#import <GameController/GameController.h>

typedef struct {
    int connected;
    int mask;
    float lx, ly, rx, ry, lt, rt;
} PadSample;

// Keep each controller in its team slot if the system reorders its list.
void ReadTeams(PadSample *blue, PadSample *red, int title)
{
    @autoreleasepool {
        static GCController *teams[2];
        NSArray<GCController *> *pads = GCController.controllers;
        for (int i=0; i<2; i++) {
            if (teams[i] && [pads indexOfObjectIdenticalTo:teams[i]] == NSNotFound) teams[i]=nil;
        }
        if (title && !teams[0] && teams[1]) {
            teams[0]=teams[1];
            teams[1]=nil;
        }
        for (GCController *pad in pads) {
            if (!pad.extendedGamepad || pad==teams[0] || pad==teams[1]) continue;
            if (!teams[0]) teams[0]=pad;
            else if (!teams[1]) teams[1]=pad;
        }
        for (int i=0; i<2; i++) {
            GCExtendedGamepad *p=teams[i].extendedGamepad;
            PadSample *s=i==0 ? blue : red;
            *s=(PadSample){0};
            if (!p) continue;
            s->connected=1;
            s->lx=p.leftThumbstick.xAxis.value;
            s->ly=p.leftThumbstick.yAxis.value;
            s->rx=p.rightThumbstick.xAxis.value;
            s->ry=p.rightThumbstick.yAxis.value;
            s->lt=p.leftTrigger.value;
            s->rt=p.rightTrigger.value;
            s->mask=p.buttonA.pressed | p.buttonB.pressed<<1 | p.buttonX.pressed<<2 | p.buttonY.pressed<<3 |
                p.leftShoulder.pressed<<4 | p.rightShoulder.pressed<<5 |
                p.leftThumbstickButton.pressed<<6 | p.rightThumbstickButton.pressed<<7 |
                p.buttonMenu.pressed<<8 | p.buttonOptions.pressed<<9 |
                p.dpad.up.pressed<<10 | p.dpad.down.pressed<<11 | p.dpad.left.pressed<<12 | p.dpad.right.pressed<<13;
        }
    }
}
