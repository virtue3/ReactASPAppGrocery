import './App.css';

import AdminSiteView from './adminSite/AdminSiteView'
import AdminHeader from './headers/AdminHeader';
import { Container } from 'react-bootstrap';

function App() {

    return (
        <>
            <Container fluid >
                <AdminHeader />
                <AdminSiteView />
            </Container>
        </>

    );

}

export default App;