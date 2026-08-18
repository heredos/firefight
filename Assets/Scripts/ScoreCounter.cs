using TMP_Ruby;
using TMPro;
using UnityEngine;

public class ScoreCounter : MonoBehaviour{
	public GameObject hint;

	private int hits=0;
	private int fires=0;
	private float lastHit;
	private bool ended = false;

	public void registerFire(int power){
		fires += power;
		GetComponent<TextMeshProUGUI>().text = "0%";
	}

	public void registerHit(){
		hits += 1;
		int percent = hits * 100 / fires;
		GetComponent<TextMeshProUGUI>().text = percent.ToString() + "%";
		lastHit = Time.fixedTime;
	}

	private void Start(){
		lastHit = Time.fixedTime;
	}

	private void Update(){
		if (!ended){
			hint.GetComponent<TextMeshProUGUI>().color = new Color(1, 1, 1, Time.fixedTime - lastHit - 10);
		}else{
			int percent = hits * 100 / fires;
			TextMeshProRuby t = hint.GetComponent<TextMeshProRuby>();
			t.Text = "<r=ひ>火</r>が" + percent.ToString() + "%<r=き>消</r>えました!\n";
			if (percent == 100){
				t.Text += "おめでとう！";
			} else if (percent>90) {
				t.Text += "もうちょっとでした！";
			}else if (percent<50){
				t.Text += "こんなに<r=むず>難</r>しいでしたか？";
			}
		}
	}

	public void End() {
		ended = true;
		hint.GetComponent<TextMeshProUGUI>().color = new Color(1, 1, 1, 1);
	}
}
