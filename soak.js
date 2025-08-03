import http from 'k6/http';
import { sleep } from 'k6';

export let options = {
    vus: 20,
    duration: '10m',
    thresholds: {
        'http_req_duration': ['p(95)<400']
    }
};

export default function () {
    http.get('http://localhost:8080/work?ms=20&cpu=false&mem=true');
    sleep(1);
}
